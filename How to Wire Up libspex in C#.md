# How to Wire Up libspex in C#

Before you get started, you'll need libspex. There are statically linked binaries available [here](https://github.com/spacexpanse/spexlib_unity) (they're in the "SpaceXpanseStateProcessor" folder). You'll also need SpaceXpanseWrapper. It wraps the C++ libspex for use with C#. You can download that [here](https://github.com/spacexpanse/spexlib_unity). You'll also need to make RPC calls. That can be done any way you wish, but we've forked BitcoinLib and modified it for SpaceXpanse. You can get that project [here](https://github.com/spacexpanse/spexlib_unity). SpaceXpanseWrapper uses BitcoinLib and exposes it through `spacexpanseGameService`, so you'll need that DLL as well. 

The following shows how to wire up libspex.

# Wiring Up SpaceXpanseWrapper

In your project:

1. Add a reference to SpaceXpanseWrapper by either adding the DLL or adding the project and then adding a reference to the project.

2. Add a `using` for SpaceXpanseWrapper.

		using SpaceXpanseWrapper;

3. Create a member variable for the wrapper.

		SpaceXpanseWrapper wrapper;

4. In a thread, construct SpaceXpanseWrapper and call its Connect method. 
	
		wrapper = new SpaceXpanseWrapper(appPath, 
			host, 
			"8900", 
			ref result, 
			CallbackFunctions.initialCallbackResult, 
			CallbackFunctions.forwardCallbackResult, 
			CallbackFunctions.backwardCallbackResult);
	
		result = wrapper.Connect(appPath, 
			FLAGS_spacexpanse_rpc_url, 
			"8900", 
			"0", 
			"memory", 
			"gamename", 
			appPath + "\\..\\SpaceXpanseStateProcessor\\database\\", 
			appPath + "\\..\\SpaceXpanseStateProcessor\\glogs\\");

5. In another thread, wait for notifications from the wrapper.

		wrapper.spacexpanseGameService.WaitForChange();

	+ When a change comes in, get the current game state and deserialise it for your GameState definition.

			BitcoinLib.Responses.GameStateResult actualState = wrapper.spacexpanseGameService.GetCurrentState();
			state = JsonConvert.DeserializeObject<GameState>(actualState.gamestate);

	+ Send the notification to the front end.

			sendingWorker.ReportProgress(0, state);

6. In the front end, get the game state from the notification thread and then update the front end.

		UpdateMyGame((GameState)e.UserState);

7. Implement your game logic the 3 callbacks defined in SpaceXpanseWrapper.
	- initialCallback
	- forwardCallback
	- backwardsCallback

Tutorials for how to implement those callbacks will be coming soon. 


