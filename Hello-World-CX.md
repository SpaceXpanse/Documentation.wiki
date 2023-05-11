#  Hello World in C#

This code sample is minimalistic. It's goal is to demonstrate how to wire up an application with the SpaceXpanse platform quickly and easily. 

HelloSpaceXpanse is a typical "Hello World!" example. It wires up the SpaceXpanse platform in a Windows forms project. 

HelloSpaceXpanse lets you say "Hello World!" on the SpaceXpanse blockchain. That's all it does.

[Download the HelloSpaceXpanse project here](Hello%20World!/Code/HelloSpaceXpanse.zip).

**NOTE:** The **only** file that is important for this tutorial is "HelloSpaceXpanse.cs". It would be best to open the solution in Visual Studio, then open the HelloSpaceXpanse.cs form and it's code. Nothing else is needed to understand the basics of wiring up libspex, sending moves and getting data. 

Follow along with the tutorial here and you'll be in a solid position to get into more advanced topics. Don't get distracted with other parts of the code. 

## Get a SpaceXpanse Wallet

You'll need a SpaceXpanse wallet and some ROD.

To start, download and install the latest [SpaceXpanse Electron wallet here](https://github.com/spacexpanse/rod-electron-wallet/releases) if you're on Windows, or the the [SpaceXpanse QT wallet](https://github.com/SpaceXpanse/rod-core-wallet/releases) if you're on Linux or Mac. The wallets automatically run the SpaceXpanse daemon, i.e. spacexpansed. (This tutorial assumes Windows.)

If you run the QT or spacexpansed, you'll need to set flags manually. They're automatically set in the Electron wallet. For more information on flags, see the [Daemon Flags tutorial](Daemon%20Flags.md).

Run the wallet or spacexpansed and give it time to fully synchronise. 

You should also get some ROD. You can buy ROD at Liquid.com or ask in the Development forum. 1 ROD is lots more than enough to get started. 

## Inside HelloSpaceXpanse

There are 4 distinct elements inside of HelloSpaceXpanse.

- HelloSpaceXpanse project: This is our "game"
- BitcoinLib project: This is used for RPCs
- SpaceXpanseWrapper project: This wraps the C++ 64-bit libspex statically linked libarary in the SpaceXpanseStateProcessor folder
- SpaceXpanseStateProcessor folder: This has the precompiled libspex binary for Windows, libspacexpansewrap.dll, and all its dependencies

While this tutorial only explains HelloSpaceXpanse, you can find more information about other elements elsewhere in the SpaceXpanse documentation and tutorials. 

# Important Considerations

[**VIDEO** Set your SpaceXpanse project to 64 bit](https://gaming.youtube.com/watch?v=kM6bhzIwYY4)

[![Set your SpaceXpanse project to 64 bit](img/Set%20your%20SpaceXpanse%20project%20to%2064-bit.png)](https://gaming.youtube.com/watch?v=kM6bhzIwYY4)

The SpaceXpanseWrapper DLL (libspacexpansewrap.dll) is 64-bit. Consequently, your project **MUST** exclude 32-bit or explicitly be set as 64-bit. See this HelloSpaceXpanse setting:

![Uncheck Prefer 32-bit](img/Prefer-32-bit-unchecked.png)

Otherwise, you must set your project to be 64-bit (x64). 

![x64](img/x64.png)

# Implementing SpaceXpanse Simplified

[**VIDEO** Simplified overview of implementing SpaceXpanse](https://gaming.youtube.com/watch?v=w4wPBOfqAjA)

[![Simplified overview of implementing SpaceXpanse](img/Simplified%20overview%20of%20implementing%20SpaceXpanse.png)](https://gaming.youtube.com/watch?v=w4wPBOfqAjA)

To implement SpaceXpanse, all you need to do is to is:

- Instantiate SpaceXpanseWraper (1 line of code)
- Connect to SpaceXpanseWrapper (1 line of code)
- Set up a listener thread to receive game states
- Implement game logic in:
	+ 3 callbacks
		- initialCallbackResult (20 lines of trivial code)
		- forwardCallbackResult
		- backwardCallbackResult
	+ Ancillary game logic
		- JSON classes
		- Helper methods
- Send moves to the SpaceXpanse blockchain
	+ This requires RPCs (can be implemented in many ways)

# Threading

It's crucial that you create threads for SpaceXpanseWrapper. 

Portions of SpaceXpanseWrapper are blocking operations and **MUST** be run in separate threads. Specifically, the `SpaceXpanseWrapper.spacexpanseGameService.WaitForChange` and `SpaceXpanseWrapper.Connect` methods. 

## Threading in HelloSpaceXpanse

In HelloSpaceXpanse, we've used BackgroundWorkers. There are more robust threading patterns available, but BackgroundWorkers are simple to understand with little complexity. 

You can implement better threading structures on your own. 

# Instantiate and Connect to SpaceXpanseWrapper

[**VIDEO** Instantiate and Connect to SpaceXpanseWrapper](https://gaming.youtube.com/watch?v=Ge06qTLZ2nE)

[![Instantiate and Connect to SpaceXpanseWrapper](img/Instantiate%20and%20Connect%20to%20SpaceXpanseWrapper.png)](https://gaming.youtube.com/watch?v=Ge06qTLZ2nE)

Instantiating and Connecting to SpaceXpanseWrapper **must** be done in a thread. The connection is a blocking operation. 

However, once connected, SpaceXpanseWrapper will immediately begin sending log data to the console and game state data to the listener, i.e. through calling the `SpaceXpanseWrapper.spacexpanseGameService.GetCurrentState` method. The log data isn't game state data though; that is examined below. 

To instantiate the wrapper, call it's constructor:

	wrapper = new SpaceXpanseWrapper(dataPath, // The path to the game's executable file. 
		Properties.Settings.Default.Host, // The host, e.g. localhost or 127.0.0.1
		"8900", // The game host port. Can be any free port.
		ref result, // An error or success message.
		CallbackFunctions.initialCallbackResult, 
		CallbackFunctions.forwardCallbackResult, 
		CallbackFunctions.backwardCallbackResult);

To connect, call the Connect method:

	result = wrapper.Connect(dataPath, // The path to the game's executable file. 
		FLAGS_spacexpanse_rpc_url, // The URL for RPC calls.
		"8900",  // The game host port. Can be any free port.
		"0", // Which network to use: Mainnet, Testnet, or Regtestnet.
		"memory", // The storage type: memory, sqlite, or lmdb.
		"helloworld", // The name of the game in the 'g/' namespace.
		dataPath + "\\..\\SpaceXpanseStateProcessor\\database\\", // Path to the database folder, e.g. SQLite.
		dataPath + "\\..\\SpaceXpanseStateProcessor\\glogs\\"); // Path to glog output folder.

# Listening for New GameStates

[**VIDEO** Listening for new GameStates](https://gaming.youtube.com/watch?v=_WwaMVVeECE)

[![Listening for new GameStates](img/Listening%20for%20new%20GameStates.png)](https://gaming.youtube.com/watch?v=_WwaMVVeECE) 

We must listen for updates in a thread. There are 4 important lines of code.

In our listener, we use the wrapper to get game states. The first thing to do is to tell the wrapper to wait until there's a new game state.

	wrapper.spacexpanseGameService.WaitForChange();

Once there's a game state, the thread resumes and we get the game state.

	BitcoinLib.Responses.GameStateResult actualState = 
		wrapper.spacexpanseGameService.GetCurrentState();

We then cast that as a `GameState` by deserialising the JSON.

	state = JsonConvert.DeserializeObject<GameState>(actualState.gamestate);

The final step in our listening thread is to send the game state to the main UI thread.

	sendingWorker.ReportProgress(0, state);

# Update the UI with the New GameState

[**VIDEO** Update the UI with the New GameState](https://gaming.youtube.com/watch?v=hqnFEUSNg7w)

[![Update the UI with the New GameState](img/Update%20the%20UI%20with%20the%20New%20GameState.png)](https://gaming.youtube.com/watch?v=hqnFEUSNg7w) 

Our listener thread casts the event argument as a `GameState` and sends it to a method that updates the game.

	UpdateHelloChat((GameState)e.UserState);

HelloSpaceXpanse merely updates a text box with what other people have said. It loops through all players and stores data in a StringBuilder.

	sb.AppendLine(v.Key + " said \"" + v.Value.hello + "\"");

We then update the textbox in the UI.

	txtHelloGameState.Text = sb.ToString();

# Sending Moves to the Blockchain

[**VIDEO** Sending Moves to the Blockchain](https://gaming.youtube.com/watch?v=w-dIikNq8Gg)

[![Sending Moves to the Blockchain](img/Sending%20Moves%20to%20the%20Blockchain.png)](https://gaming.youtube.com/watch?v=w-dIikNq8Gg) 

You don't need to be running an instance of a game to send moves. 

Moves can be sent arbitrarily in many ways. Here are some ways:

- From spacexpanse-cli
- From the SpaceXpanse QT console
- Sending to spacexpansed
- Etc.

When processing moves, you **must** guard against invalid moves with robust error checking. See the code for example error checks. 

In HelloSpaceXpanse, we build the move in a string then send it:

	string hello = "{\"g\":{\"helloworld\":{\"m\":\"" + txtHelloWorld.Text + "\"}}}";
	spacexpanseService.NameUpdate(this.cbxNames.GetItemText(this.cbxNames.SelectedItem), 
		hello, 
		new object());

<!-- # Game Logic

As mentioned above, game logic is handled similar to the following:

- 3 callbacks
	- initialCallbackResult
	- forwardCallbackResult
	- backwardCallbackResult
- Ancillary game logic
	- JSON classes
	- Helper methods

THIS IS A STUB. THIS PORTION OF THE HELLO WORLD TUTORIAL WILL FOLLOW. -->


Done!

Try running HelloSpaceXpanse and then say hello to everyone! 




