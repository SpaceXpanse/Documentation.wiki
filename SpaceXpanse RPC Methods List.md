# SpaceXpanse RPC Methods List

The following is an exhaustive list and can be obtained through the SpaceXpanse QT or Electron wallet console by typing `help`. 

For more information on any given method, type `help <command>` in the console. 

For guidance and help with the most important methods for SpaceXpanse, see the [SpaceXpanse RPC Methods](SpaceXpanse-RPC-Methods) tutorial. 

Also see [Bitcoin Developer Reference](https://bitcoin.org/en/developer-reference#block-chain-rpcs) for additional information on these methods. Note that the Bitcoin documentation is not completely up to date and some information is missing. 

## <a href="SpaceXpanse-RPC-Methods-Reference#Blockchain">Blockchain<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#getbestblockhash">getbestblockhash<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getblock">getblock<a> "blockhash" ( verbosity ) 
- <a href="SpaceXpanse-RPC-Methods-Reference#getblockchaininfo">getblockchaininfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getblockcount">getblockcount<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getblockhash">getblockhash<a> height
- <a href="SpaceXpanse-RPC-Methods-Reference#getblockheader">getblockheader<a> "hash" ( verbose )
- <a href="SpaceXpanse-RPC-Methods-Reference#getblockstats">getblockstats<a> hash_or_height ( stats )
- <a href="SpaceXpanse-RPC-Methods-Reference#getchaintips">getchaintips<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getchaintxstats">getchaintxstats<a> ( nblocks blockhash )
- <a href="SpaceXpanse-RPC-Methods-Reference#getdifficulty">getdifficulty<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getmempoolancestors">getmempoolancestors<a> txid ( verbose )
- <a href="SpaceXpanse-RPC-Methods-Reference#getmempooldescendants">getmempooldescendants<a> txid ( verbose )
- <a href="SpaceXpanse-RPC-Methods-Reference#getmempoolentry">getmempoolentry<a> txid
- <a href="SpaceXpanse-RPC-Methods-Reference#getmempoolinfo">getmempoolinfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getrawmempool">getrawmempool<a> ( verbose )
- <a href="SpaceXpanse-RPC-Methods-Reference#gettxout">gettxout<a> "txid" n ( include_mempool )
- <a href="SpaceXpanse-RPC-Methods-Reference#gettxoutproof">gettxoutproof<a> ["txid",...] ( blockhash )
- <a href="SpaceXpanse-RPC-Methods-Reference#gettxoutsetinfo">gettxoutsetinfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#preciousblock">preciousblock<a> "blockhash"
- <a href="SpaceXpanse-RPC-Methods-Reference#pruneblockchain">pruneblockchain<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#savemempool">savemempool<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#scantxoutset">scantxoutset<a> &lt;action&gt; ( &lt;scanobjects&gt; )
- <a href="SpaceXpanse-RPC-Methods-Reference#verifychain">verifychain<a> ( checklevel nblocks )
- <a href="SpaceXpanse-RPC-Methods-Reference#verifytxoutproof">verifytxoutproof<a> "proof"

## <a href="SpaceXpanse-RPC-Methods-Reference#Control">Control<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#getmemoryinfo">getmemoryinfo<a> ("mode")
- <a href="SpaceXpanse-RPC-Methods-Reference#help">help<a> ( "command" )
- <a href="SpaceXpanse-RPC-Methods-Reference#logging">logging<a> ( &lt;include&gt; &lt;exclude&gt; )
- <a href="SpaceXpanse-RPC-Methods-Reference#stop">stop<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#uptime">uptime<a> 

## <a href="SpaceXpanse-RPC-Methods-Reference#Game">Game<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#game_sendupdates">game_sendupdates</a> "gameid" "fromblock" ("toblock")
- <a href="SpaceXpanse-RPC-Methods-Reference#trackedgames">trackedgames<a> ("command" "gameid")

## <a href="SpaceXpanse-RPC-Methods-Reference#Generating">Generating<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#generate">generate<a> nblocks ( maxtries ) ( algo )
- <a href="SpaceXpanse-RPC-Methods-Reference#generatetoaddress">generatetoaddress<a> nblocks address (maxtries) (algo)

## <a href="SpaceXpanse-RPC-Methods-Reference#Mining">Mining<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#createauxblock">createauxblock<a> &lt;address&gt;
- <a href="SpaceXpanse-RPC-Methods-Reference#creatework">creatework<a> &lt;address&gt;
- <a href="SpaceXpanse-RPC-Methods-Reference#getauxblock">getauxblock<a> (hash auxpow)
- <a href="SpaceXpanse-RPC-Methods-Reference#getblocktemplate">getblocktemplate<a> ( TemplateRequest )
- <a href="SpaceXpanse-RPC-Methods-Reference#getmininginfo">getmininginfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getnetworkhashps">getnetworkhashps<a> ( nblocks height )
- <a href="SpaceXpanse-RPC-Methods-Reference#getwork">getwork<a> ((hash) data)
- <a href="SpaceXpanse-RPC-Methods-Reference#prioritisetransaction">prioritisetransaction<a> &lt;txid&gt; &lt;dummy value&gt; &lt;fee delta&gt;
- <a href="SpaceXpanse-RPC-Methods-Reference#submitauxblock">submitauxblock<a> &lt;hash&gt; &lt;auxpow&gt;
- <a href="SpaceXpanse-RPC-Methods-Reference#submitblock">submitblock<a> "hexdata"  ( "dummy" )
- <a href="SpaceXpanse-RPC-Methods-Reference#submitheader">submitheader<a> "hexdata"
- <a href="SpaceXpanse-RPC-Methods-Reference#submitwork">submitwork<a> (&lt;hash&gt;) &lt;data&gt;

## <a href="SpaceXpanse-RPC-Methods-Reference#Names">Names<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#name_checkdb">name_checkdb<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#name_history">name_history<a> "name"
- <a href="SpaceXpanse-RPC-Methods-Reference#name_list">name_list<a> ("name")
- <a href="SpaceXpanse-RPC-Methods-Reference#name_pending">name_pending<a> ("name")
- <a href="SpaceXpanse-RPC-Methods-Reference#name_register">name_register<a> "name" "value" ("options")
- <a href="SpaceXpanse-RPC-Methods-Reference#name_scan">name_scan<a> ("start" ("count" ("options")))
- <a href="SpaceXpanse-RPC-Methods-Reference#name_show">name_show<a> "name"
- <a href="SpaceXpanse-RPC-Methods-Reference#name_update">name_update<a> "name" "value" ("options")
- <a href="SpaceXpanse-RPC-Methods-Reference#sendtoname">sendtoname<a> "name" amount ( "comment" "comment_to" subtractfeefromamount replaceable conf_target "estimate_mode")

## <a href="SpaceXpanse-RPC-Methods-Reference#Network">Network<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#addnode">addnode<a> "node" "add|remove|onetry"
- <a href="SpaceXpanse-RPC-Methods-Reference#clearbanned">clearbanned<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#disconnectnode">disconnectnode<a> "[address]" [nodeid]
- <a href="SpaceXpanse-RPC-Methods-Reference#getaddednodeinfo">getaddednodeinfo<a> ( "node" )
- <a href="SpaceXpanse-RPC-Methods-Reference#getconnectioncount">getconnectioncount<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getnettotals">getnettotals<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getnetworkinfo">getnetworkinfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getnodeaddresses">getnodeaddresses<a> ( count )
- <a href="SpaceXpanse-RPC-Methods-Reference#getpeerinfo">getpeerinfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#listbanned">listbanned<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#ping">ping<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#setban">setban<a> "subnet" "add|remove" (bantime) (absolute)
- <a href="SpaceXpanse-RPC-Methods-Reference#setnetworkactive">setnetworkactive<a> true|false

## <a href="SpaceXpanse-RPC-Methods-Reference#Rawtransactions">Rawtransactions<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#combinepsbt">combinepsbt<a> ["psbt",...]
- <a href="SpaceXpanse-RPC-Methods-Reference#combinerawtransaction">combinerawtransaction<a> ["hexstring",...]
- <a href="SpaceXpanse-RPC-Methods-Reference#converttopsbt">converttopsbt<a> "hexstring" ( permitsigdata iswitness )
- <a href="SpaceXpanse-RPC-Methods-Reference#createpsbt">createpsbt<a> [{"txid":"id","vout":n},...] [{"address":amount},{"data":"hex"},...] ( locktime ) ( replaceable )
- <a href="SpaceXpanse-RPC-Methods-Reference#createrawtransaction">createrawtransaction<a> [{"txid":"id","vout":n},...] [{"address":amount},{"data":"hex"},...] ( locktime ) ( replaceable )
- <a href="SpaceXpanse-RPC-Methods-Reference#decodepsbt">decodepsbt<a> "psbt"
- <a href="SpaceXpanse-RPC-Methods-Reference#decoderawtransaction">decoderawtransaction<a> "hexstring" ( iswitness )
- <a href="SpaceXpanse-RPC-Methods-Reference#decodescript">decodescript<a> "hexstring"
- <a href="SpaceXpanse-RPC-Methods-Reference#finalizepsbt">finalizepsbt<a> "psbt" ( extract )
- <a href="SpaceXpanse-RPC-Methods-Reference#fundrawtransaction">fundrawtransaction<a> "hexstring" ( options iswitness )
- <a href="SpaceXpanse-RPC-Methods-Reference#getrawtransaction">getrawtransaction<a> "txid" ( verbose "blockhash" )
- <a href="SpaceXpanse-RPC-Methods-Reference#namerawtransaction">namerawtransaction<a> "hexstring" vout nameop
- <a href="SpaceXpanse-RPC-Methods-Reference#sendrawtransaction">sendrawtransaction<a> "hexstring" ( allowhighfees )
- <a href="SpaceXpanse-RPC-Methods-Reference#signrawtransactionwithkey">signrawtransactionwithkey<a> "hexstring" ["privatekey1",...] ( [{"txid":"id","vout":n,"scriptPubKey":"hex","redeemScript":"hex"},...] sighashtype )
- <a href="SpaceXpanse-RPC-Methods-Reference#testmempoolaccept">testmempoolaccept<a> ["rawtxs"] ( allowhighfees )

## <a href="SpaceXpanse-RPC-Methods-Reference#Util">Util<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#createmultisig">createmultisig<a> nrequired ["key",...] ( "address_type" )
- <a href="SpaceXpanse-RPC-Methods-Reference#estimatesmartfee">estimatesmartfee<a> conf_target ("estimate_mode")
- <a href="SpaceXpanse-RPC-Methods-Reference#signmessagewithprivkey">signmessagewithprivkey<a> "privkey" "message"
- <a href="SpaceXpanse-RPC-Methods-Reference#validateaddress">validateaddress<a> "address"
- <a href="SpaceXpanse-RPC-Methods-Reference#verifymessage">verifymessage<a> "address" "signature" "message"

## <a href="SpaceXpanse-RPC-Methods-Reference#Wallet">Wallet<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#abandontransaction">abandontransaction<a> "txid"
- <a href="SpaceXpanse-RPC-Methods-Reference#abortrescan">abortrescan<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#addmultisigaddress">addmultisigaddress<a> nrequired ["key",...] ( "label" "address_type" )
- <a href="SpaceXpanse-RPC-Methods-Reference#backupwallet">backupwallet<a> "destination"
- <a href="SpaceXpanse-RPC-Methods-Reference#bumpfee">bumpfee<a> "txid" ( options ) 
- <a href="SpaceXpanse-RPC-Methods-Reference#createwallet">createwallet<a> "wallet_name" ( disable_private_keys )
- <a href="SpaceXpanse-RPC-Methods-Reference#dumpprivkey">dumpprivkey<a> "address"
- <a href="SpaceXpanse-RPC-Methods-Reference#dumpwallet">dumpwallet<a> "filename"
- <a href="SpaceXpanse-RPC-Methods-Reference#encryptwallet">encryptwallet<a> "passphrase"
- <a href="SpaceXpanse-RPC-Methods-Reference#getaddressesbylabel">getaddressesbylabel<a> "label"
- <a href="SpaceXpanse-RPC-Methods-Reference#getaddressinfo">getaddressinfo<a> "address"
- <a href="SpaceXpanse-RPC-Methods-Reference#getbalance">getbalance<a> ( "(dummy)" minconf include_watchonly )
- <a href="SpaceXpanse-RPC-Methods-Reference#getnewaddress">getnewaddress<a> ( "label" "address_type" )
- <a href="SpaceXpanse-RPC-Methods-Reference#getrawchangeaddress">getrawchangeaddress<a> ( "address_type" )
- <a href="SpaceXpanse-RPC-Methods-Reference#getreceivedbyaddress">getreceivedbyaddress<a> "address" ( minconf )
- <a href="SpaceXpanse-RPC-Methods-Reference#getreceivedbylabel">getreceivedbylabel<a> "label" ( minconf )
- <a href="SpaceXpanse-RPC-Methods-Reference#gettransaction">gettransaction<a> "txid" ( include_watchonly )
- <a href="SpaceXpanse-RPC-Methods-Reference#getunconfirmedbalance">getunconfirmedbalance<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#getwalletinfo">getwalletinfo<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#importaddress">importaddress<a> "address" ( "label" rescan p2sh )
- <a href="SpaceXpanse-RPC-Methods-Reference#importmulti">importmulti<a> "requests" ( "options" )
- <a href="SpaceXpanse-RPC-Methods-Reference#importprivkey">importprivkey<a> "privkey" ( "label" ) ( rescan )
- <a href="SpaceXpanse-RPC-Methods-Reference#importprunedfunds">importprunedfunds<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#importpubkey">importpubkey<a> "pubkey" ( "label" rescan )
- <a href="SpaceXpanse-RPC-Methods-Reference#importwallet">importwallet<a> "filename"
- <a href="SpaceXpanse-RPC-Methods-Reference#keypoolrefill">keypoolrefill<a> ( newsize )
- <a href="SpaceXpanse-RPC-Methods-Reference#listaddressgroupings">listaddressgroupings<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#listlabels">listlabels<a> ( "purpose" )
- <a href="SpaceXpanse-RPC-Methods-Reference#listlockunspent">listlockunspent<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#listreceivedbyaddress">listreceivedbyaddress<a> ( minconf include_empty include_watchonly address_filter )
- <a href="SpaceXpanse-RPC-Methods-Reference#listreceivedbylabel">listreceivedbylabel<a> ( minconf include_empty include_watchonly)
- <a href="SpaceXpanse-RPC-Methods-Reference#listsinceblock">listsinceblock<a> ( "blockhash" target_confirmations include_watchonly include_removed )
- <a href="SpaceXpanse-RPC-Methods-Reference#listtransactions">listtransactions<a> (dummy count skip include_watchonly)
- <a href="SpaceXpanse-RPC-Methods-Reference#listunspent">listunspent<a> ( minconf maxconf  ["addresses",...] [include_unsafe] [query_options])
- <a href="SpaceXpanse-RPC-Methods-Reference#listwalletdir">listwalletdir<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#listwallets">listwallets<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#loadwallet">loadwallet<a> "filename"
- <a href="SpaceXpanse-RPC-Methods-Reference#lockunspent">lockunspent<a> unlock ([{"txid":"txid","vout":n},...])
- <a href="SpaceXpanse-RPC-Methods-Reference#removeprunedfunds">removeprunedfunds<a> "txid"
- <a href="SpaceXpanse-RPC-Methods-Reference#rescanblockchain">rescanblockchain<a> ("start_height") ("stop_height")
- <a href="SpaceXpanse-RPC-Methods-Reference#sendmany">sendmany<a> "" {"address":amount,...} ( minconf "comment" ["address",...] replaceable conf_target "estimate_mode")
- <a href="SpaceXpanse-RPC-Methods-Reference#sendtoaddress">sendtoaddress<a> "address" amount ( "comment" "comment_to" subtractfeefromamount replaceable conf_target "estimate_mode")
- <a href="SpaceXpanse-RPC-Methods-Reference#sethdseed">sethdseed<a> ( "newkeypool" "seed" )
- <a href="SpaceXpanse-RPC-Methods-Reference#setlabel">setlabel<a> "address" "label"
- <a href="SpaceXpanse-RPC-Methods-Reference#settxfee">settxfee<a> amount
- <a href="SpaceXpanse-RPC-Methods-Reference#signmessage">signmessage<a> "address" "message"
- <a href="SpaceXpanse-RPC-Methods-Reference#signrawtransactionwithwallet">signrawtransactionwithwallet<a> "hexstring" ( [{"txid":"id","vout":n,"scriptPubKey":"hex","redeemScript":"hex"},...] sighashtype )
- <a href="SpaceXpanse-RPC-Methods-Reference#unloadwallet">unloadwallet<a> ( "wallet_name" )
- <a href="SpaceXpanse-RPC-Methods-Reference#walletcreatefundedpsbt">walletcreatefundedpsbt<a> [{"txid":"id","vout":n},...] [{"address":amount},{"data":"hex"},...] ( locktime ) ( replaceable ) ( options bip32derivs )
- <a href="SpaceXpanse-RPC-Methods-Reference#walletlock">walletlock<a> 
- <a href="SpaceXpanse-RPC-Methods-Reference#walletpassphrase">walletpassphrase<a> "passphrase" timeout
- <a href="SpaceXpanse-RPC-Methods-Reference#walletpassphrasechange">walletpassphrasechange<a> "oldpassphrase" "newpassphrase"
- <a href="SpaceXpanse-RPC-Methods-Reference#walletprocesspsbt">walletprocesspsbt<a> "psbt" ( sign "sighashtype" bip32derivs )

## <a href="SpaceXpanse-RPC-Methods-Reference#Zmq">Zmq<a>

- <a href="SpaceXpanse-RPC-Methods-Reference#getzmqnotifications">getzmqnotifications<a> 

