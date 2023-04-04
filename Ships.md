# Ships

The following documents how to get Ships up and running and how to play the game. The basic steps are:

1. Get a SpaceXpanse Electron wallet
1. Get some ROD
1. Download and run Ships
1. Create or join a Ships Side Channel
1. Play Ships


## 1. SpaceXpanse Wallet

The first thing you need is the SpaceXpanse Electron wallet. Download it from the SpaceXpanse Download page here:

https://github.com/SpaceXpanse/rod-core-wallet/releases

When you install the wallet, there’s an option to download the blockchain. This will significantly accelerate the blockchain synchronization. Choose “Yes” if your blockchain isn’t already sync’d. The blockchain will then quickly synchronize.

## 2. ROD

You need a tiny amount of ROD to buy your SpaceXpanse name and pay transactions fees when you open/close a Side Channel. If you don’t have any ROD, go to our Ships Discord channel and ask for some. Make sure to paste in your ROD address from the Electron wallet that you got above. An admin will respond as soon as possible and send you some. The Ships Discord channel is here:

https://discord.gg/uPJdncgrBe

## 3. Download and Run Ships

Go to the Ships page and download the latest build from there.

https://github.com/SpaceXpanse/libspex/releases

Unzip the archive to a new folder then double-click the “Ships.exe” file to run Ships. You must wait for it to synchronise. You can see that in the top menu bar beside “State”. Also, see #4 in the diagram in step 4 below.

The first screen if to choose a screen resolution. Check “Windowed” and choose a resolution then click “Play!”.

![Ships configuration](img/Ships-configuration.png)

On the next screen, check the “Run GSP Locally” checkbox. This is critically important as it runs the actual game, which is separate from the lovely GUI. Next, click the Submit button. 

![Run GSP locally](img/Run-GSP-locally.png)

On the next screen, choose a username under “select account” then click “go”, or enter a new name and click “submit”.

![Choose name](img/Choose-name.png)

The game then starts.

## 4. Create or Join a Ships Side Channel

The Ships game is played in Side Channels. You must either create one and wait for an opponent to join, or you can join an existing one.

To create a Side Channel:

1. Click the LOBBY menu (1)
1. Click CREATE CHANNEL+ (2)
1. Done

You must then wait for an opponent to join.

To join an existing channel:

1. Click the LOBBY menu (1)
1. In the lobby, click a green Join button to join that channel (3)
1. Done

You’re now playing Ships with an opponent!

![Create or join a Side Channel](img/Create-join-game-channel.png)

NOTE: Creating, closing, and joining a Side Channel takes 1 block.

## 5. Play Ships

To start, both players must drag ships onto their board. Double-click a ship to rotate it.

When you are finished placing your ships, click the Submit Position button in the upper-right corner.

![Submit the positions of your ships](img/Submit-position-of-ships.png)

When it is your turn, you’ll see “YOUR TURN!” beside a blue circle in the upper-right corner (5). Double-click on an empty square in the red grid to fire a shot at your opponent (6).

![Shoot when its your turn](img/Your-turn-shoot.png)

Continue back and forth until one player’s entire fleet has been sunk.

The Side Channel will automatically close when the game is over. It takes 1 block for the channel to close. A victory (or defeat) message is then displayed.

![Game over - you won](img/Game-finished-you-won.png)






