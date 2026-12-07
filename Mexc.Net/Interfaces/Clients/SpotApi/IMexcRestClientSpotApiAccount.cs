using Mexc.Net.Enums;
using Mexc.Net.Objects.Models;
using Mexc.Net.Objects.Models.Spot;

namespace Mexc.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Mexc Spot account endpoints. Account endpoints include balance info, withdraw/deposit info and requesting and account settings
    /// </summary>
    public interface IMexcRestClientSpotApiAccount
    {
        /// <summary>
        /// Get account and balance info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/spot-account-trade/account-information" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/account
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcAccountInfo>> GetAccountInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Get KYC status for the account
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/spot-account-trade/query-kyc-status" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/kyc/status
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcKycStatus>> GetKycStatusAsync(CancellationToken ct = default);

        /// <summary>
        /// Get API key info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/spot-account-trade/query-api-key-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/apiKeyInfo
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<MexcApiKey>> GetApiKeyInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Get a list of user assets and deposit/withdrawal data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/query-the-currency-information" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/config/getall
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcUserAsset[]>> GetUserAssetsAsync(CancellationToken ct = default);

        /// <summary>
        /// Withdraw funds
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/withdrawnew" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/capital/withdraw
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `BTC`</param>
        /// <param name="address">["<c>address</c>"] Address to withdraw to</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity to withdraw</param>
        /// <param name="clientOrderId">["<c>withdrawOrderId</c>"] Order id</param>
        /// <param name="network">["<c>netWork</c>"] Network to use</param>
        /// <param name="memo">["<c>memo</c>"] Memo</param>
        /// <param name="remark">["<c>remark</c>"] Remark</param>
        /// <param name="contractAddress">["<c>contractAddress</c>"] Asset contract address</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcId>> WithdrawAsync(string asset, string address, decimal quantity, string? clientOrderId = null, string? network = null, string? memo = null, string? remark = null, string? contractAddress = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel a withdrawal
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/cancel-withdraw" /><br />
        /// Endpoint:<br />
        /// DELETE /api/v3/capital/withdraw
        /// </para>
        /// </summary>
        /// <param name="withdrawId">["<c>id</c>"] The id of the withdrawal to cancel</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcId>> CancelWithdrawAsync(string withdrawId, CancellationToken ct = default);

        /// <summary>
        /// Get deposit history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/deposit-historysupporting-network" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/deposit/hisrec
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `BTC`</param>
        /// <param name="status">["<c>status</c>"] Filter by status</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Filter by limit</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcDeposit[]>> GetDepositHistoryAsync(string? asset = null, DepositStatus? status = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get withdrawal history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/withdraw-history-supporting-network" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/withdraw/history
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `BTC`</param>
        /// <param name="status">["<c>status</c>"] Filter by status</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Filter by limit</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcWithdrawal[]>> GetWithdrawHistoryAsync(string? asset = null, WithdrawStatus? status = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Generate a deposit address
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/generate-deposit-address-supporting-network" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/capital/deposit/address
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `BTC`</param>
        /// <param name="network">["<c>network</c>"] Network</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcDepositAddress[]>> GenerateDepositAddressAsync(string asset, string network, CancellationToken ct = default);

        /// <summary>
        /// Get deposit addresses
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/deposit-address-supporting-network" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/deposit/address
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Asset, for example `BTC`</param>
        /// <param name="network">["<c>network</c>"] Filter by network</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcDepositAddress[]>> GetDepositAddressesAsync(string asset, string? network = null, CancellationToken ct = default);

        /// <summary>
        /// Get withdrawal addresses
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/withdraw-address-supporting-network" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/withdraw/address
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `BTC`</param>
        /// <param name="page">["<c>page</c>"] Page</param>
        /// <param name="pageSize">["<c>limit</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcPaginated<MexcWithdrawAddress[]>>> GetWithdrawAddressesAsync(string? asset = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Transfer between accounts
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/user-universal-transfer" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/capital/transfer
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>asset</c>"] The asset to transfer, for example `BTC`</param>
        /// <param name="fromAccountType">["<c>fromAccountType</c>"] From account</param>
        /// <param name="toAccountType">["<c>toAccountType</c>"] To account</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcTransferId>> TransferAsync(string asset, AccountType fromAccountType, AccountType toAccountType, decimal quantity, CancellationToken ct = default);

        /// <summary>
        /// Get user transfer history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/query-user-universal-transfer-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/transfer
        /// </para>
        /// </summary>
        /// <param name="fromAccount">["<c>fromAccountType</c>"] From account type</param>
        /// <param name="toAccount">["<c>toAccountType</c>"] To account type</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page</param>
        /// <param name="pageSize">["<c>size</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcRows<MexcTransfer[]>>> GetTransferHistoryAsync(AccountType fromAccount, AccountType toAccount, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Get info on a transfer
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/query-user-universal-transfer-history-by-tranid" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/transfer/tranId
        /// </para>
        /// </summary>
        /// <param name="transferId">["<c>tranId</c>"] Transfer id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcTransfer>> GetTransferAsync(string transferId, CancellationToken ct = default);

        /// <summary>
        /// Get dust assets which can be converted
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/get-assets-that-can-be-converted-into-mx" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/convert/list
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcEligibleDust[]>> GetAssetsForDustTransferAsync(CancellationToken ct = default);

        /// <summary>
        /// Convert small amount (dust) of certain assets to equal value Mx
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/dust-transfer" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/capital/convert
        /// </para>
        /// </summary>
        /// <param name="assets">["<c>asset</c>"] Assets to convert, for example `BTC`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcDustResult>> DustTransferAsync(IEnumerable<string> assets, CancellationToken ct = default);

        /// <summary>
        /// Get dust transfer log
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/dustlog" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/convert
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page</param>
        /// <param name="pageSize">["<c>limit</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcPaginated<MexcDustLog[]>>> GetDustLogAsync(DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Transfer an asset to another user on MEXC
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/internal-transfer" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/capital/transfer/internal
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>asset</c>"] Asset to transfer</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity to transfer</param>
        /// <param name="toAccountType">["<c>toAccountType</c>"] Type of identifier to transfer to</param>
        /// <param name="toAccount">["<c>toAccount</c>"] Account identifier</param>
        /// <param name="areaCode">["<c>areaCode</c>"] Area code</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcTransferId>> TransferInternalAsync(
            string asset,
            decimal quantity,
            TransferAccountType toAccountType,
            string toAccount,
            string? areaCode = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get internal transfer history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/wallet-endpoints/query-internal-transfer-history" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/capital/transfer/internal
        /// </para>
        /// </summary>
        /// <param name="transferId">["<c>tranId</c>"] Filter by transfer id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page</param>
        /// <param name="pageSize">["<c>limit</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcPaginated<MexcInternalTransfer[]>>> GetInternalTransferHistoryAsync(string? transferId = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Set MX deduction status
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/spot-account-trade/enable-mx-deduct" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/mxDeduct/enable
        /// </para>
        /// </summary>
        /// <param name="enabled">["<c>mxDeductEnable</c>"] Enabled</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcDeductStatus>> SetMxDeductionAsync(bool enabled, CancellationToken ct = default);

        /// <summary>
        /// Get MX deduction status
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/spot-account-trade/query-mx-deduct-status" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/mxDeduct/enable
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcDeductStatus>> GetMxDeductionStatusAsync(CancellationToken ct = default);

        /// <summary>
        /// Get trade fee for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/spot-account-trade/query-symbol-commission" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/tradeFee
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `BTCUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcTradeFee>> GetTradeFeeAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Starts a user stream by requesting a listen key. This listen key can be used in a subsequent request to user subscribe methods in the socket client. The stream will close after 60 minutes unless <see cref="KeepAliveUserStreamAsync">KeepAliveUserStreamAsync</see> is called.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/listen-key#generate-listen-key" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/userDataStream
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<string>> StartUserStreamAsync(CancellationToken ct = default);

        /// <summary>
        /// Sends a keep alive for the current user stream listen key to keep the stream from closing. Stream auto closes after 60 minutes if no keep alive is send. 30 minute interval for keep alive is recommended.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/listen-key#extend-listen-key-validity" /><br />
        /// Endpoint:<br />
        /// PUT /api/v3/userDataStream
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenKey</c>"] Listen key</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> KeepAliveUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Stops the current user stream
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/listen-key#close-listen-key" /><br />
        /// Endpoint:<br />
        /// DELETE /api/v3/userDataStream
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenKey</c>"] Listen key</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> StopUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Get rebate history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/rebate-endpoints/get-rebate-history-records" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/rebate/taxQuery
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcPaginated<MexcRebate[]>>> GetRebateHistoryAsync(DateTime? startTime = null, DateTime? endTime = null, int? page = null, CancellationToken ct = default);

        /// <summary>
        /// Get rebate details
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/rebate-endpoints/get-rebate-records-detail" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/rebate/detail
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcPaginated<MexcRebateDetails[]>>> GetRebateDetailsAsync(DateTime? startTime = null, DateTime? endTime = null, int? page = null, CancellationToken ct = default);

        /// <summary>
        /// Get rebate kickback info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/rebate-endpoints/get-self-rebate-records-detail" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/rebate/detail/kickback
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcPaginated<MexcRebateDetails[]>>> GetRebateKickbackAsync(DateTime? startTime = null, DateTime? endTime = null, int? page = null, CancellationToken ct = default);

        /// <summary>
        /// Get affiliate commission records
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/rebate-endpoints/get-affiliate-commission-record-affiliate-only" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/rebate/affiliate/commission
        /// </para>
        /// </summary>
        /// <param name="uid">["<c>uid</c>"] Filter by user id</param>
        /// <param name="inviteCode">["<c>inviteCode</c>"] Filter by invite code</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="pageSize">["<c>pageSize</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<MexcAffiliateCommissions>> GetAffiliateCommissionAsync(string? uid = null, string? inviteCode = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);
    }
}
