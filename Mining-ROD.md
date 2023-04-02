# Mining ROD

SpaceXpanse uses a unique [triple-purpose mining](https://github.com/SpaceXpanse/rod-core-wallet/blob/master/doc/spacexpanse/mining.md) strategy to arrive at consensus and secure the blockchain. Two algorithms are used:

1. SHA-256d (merge mined)
1. Neo-scrypt (solo or pool mined)

SHA-256d miners receive 25% of the block rewards while neo-scrypt miners receive 75%. 

## Mining Pools

The following are pools you can mine with.

- SHA-256d: [MiningPoolStats](https://miningpoolstats.stream/spacexpanse-sha)
- Neo-scrypt: [MiningPoolStats](https://miningpoolstats.stream/spacexpanse-neoscrypt)
- Neo-scrypt: [Zergpool](https://zergpool.com/site/mining?algo=neoscrypt-spacexpanse)
- Neo-scrypt: [F2pool](https://www.f2pool.com/coin/spacexpanse)
- Neo-scrypt: [zpool](https://zpool.ca/coins)
- Neo-scrypt: [flarehashr](https://yiimp.flarehashr.com/ )

### Neo-scrypt Pool Mining

For neo-scrypt pool mining, use this modified ccminer for Nvidia GPUs:

https://github.com/spacexpanse/ccminer/releases

Run the miner as shown. Note the algorithm option.

    ccminer -a neoscrypt-spacexpanse -o stratum+tcp://eu.bsod.pw:2534 -u walletaddress -p x

You can also use this for AMD GPUs

https://github.com/spacexpanse/sgminer/releases

## Solo Mine Neo-scrypt

To solo mining neo-scrypt, you need an Nvidia GPU and ccminer from here:

https://github.com/spacexpanse/ccminer/releases

Run ccminer as shown below (if not using the electron wallet you can remove the parts of the URL after the port). 

    ccminer -a neoscrypt -o http://127.0.0.1:11999 -O user:pass

You have to set a user:pass in the [spacexpanse.conf](spacexpanse.conf) file.







