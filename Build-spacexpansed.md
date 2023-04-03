# Build spacexpansed

Follow the instructions below to build spacexpansed from source.

## Update and Upgrade Ubuntu

Open a terminal and issue the following commands.

    sudo apt-get update
    sudo apt-get upgrade

## Install Dependencies

Issue the following command to install dependencies.

    sudo apt-get install build-essential libtool autotools-dev automake pkg-config libssl-dev libevent-dev bsdmainutils python3 libboost-system-dev libboost-filesystem-dev libboost-chrono-dev libboost-test-dev libboost-thread-dev

## Build spacexpansed

Next, build and install spacexpansed with the commands below. 

Regarding the `git checkout 1.2`, visit [https://github.com/SpaceXpanse/rod-core-wallet/branches](https://github.com/SpaceXpanse/rod-core-wallet/branches) and choose the most up-to-date version, e.g. 1.1, 1.2, 1.3, etc.

Regarding `make -j2`, "2" is the number of cores to use to build spacexpansed. Choose a higher number to build spacexpansed faster. 

    git clone https://github.com/SpaceXpanse/rod-core-wallet
    cd spacexpanse
    git checkout 1.7
    ./autogen.sh
    ./configure
    make -j2
    sudo make install

# CONGRATULATIONS!

You just built spacexpansed!

You can now run and use:

- spacexpanse-qt
- spacexpanse-cli
- spacexpansed

[See here for how to run spacexpansed with options](https://github.com/SpaceXpanse/Documentation/wiki/First-steps).
