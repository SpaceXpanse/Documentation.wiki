// Copyright (c) 2014 - 2016 George Kimionis
// See the accompanying file LICENSE for the Software License Aggrement

using BitcoinLib.CoinParameters.SpaceXpanse;

namespace BitcoinLib.Services.Coins.SpaceXpanse
{
    public class SpaceXpanseService : CoinService, ISpaceXpanseService
    {
        public SpaceXpanseService(bool useTestnet = false) : base(useTestnet)
        {
        }

        public SpaceXpanseService(string daemonUrl, string rpcUsername, string rpcPassword, string walletPassword = null)
            : base(daemonUrl, rpcUsername, rpcPassword, walletPassword)
        {
        }

        public SpaceXpanseService(string daemonUrl, string rpcUsername, string rpcPassword, string walletPassword, short rpcRequestTimeoutInSeconds)
            : base(daemonUrl, rpcUsername, rpcPassword, walletPassword, rpcRequestTimeoutInSeconds)
        {
        }

        public SpaceXpanseConstants.Constants Constants => SpaceXpanseConstants.Constants.Instance;
    }
}