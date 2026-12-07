using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects.Sockets;
using Mexc.Net.Enums;
using Mexc.Net.Objects.Models;
using Mexc.Net.Objects.Models.Spot;

namespace Mexc.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Spot API socket subscriptions and requests
    /// </summary>
    public interface IMexcSocketClientSpotApi: ISocketApiClient<MexcCredentials>
    {
        /// <summary>
        /// Get the shared socket subscription client. For new implementations prefer <see cref="SharedApi"/>
        /// </summary>
        IMexcSocketClientSpotApiShared SharedClient { get; }
        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        IMexcSocketClientSpotSharedApi SharedApi { get; }

        /// <summary>
        /// During reconnection the listenkey which was provided can be renewed by the client. This means the keep-alive mechanism should use this new listen key. Only called when manually providing the listen key
        /// </summary>
        public event Action<ListenKeyRenewedEvent>? ListenkeyRenewed;

        /// <summary>
        /// Subscribe to trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/trade-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.aggre.deals.v3.api.pb@{interval}ms@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<MexcStreamTrade[]>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/trade-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.aggre.deals.v3.api.pb@{interval}ms@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="updateInterval">Interval for updates, either 10 or 100 ms</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, int updateInterval, Action<DataEvent<MexcStreamTrade[]>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/trade-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.aggre.deals.v3.api.pb@{interval}ms@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols to subscribe, for example `BTCUSDT`</param>
        /// <param name="updateInterval">Interval for updates, either 10 or 100 ms</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, int updateInterval, Action<DataEvent<MexcStreamTrade[]>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/k-line-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.kline.v3.api.pb@{symbol}@{interval}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="interval">The interval of the candles</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<MexcStreamKline>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/k-line-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.kline.v3.api.pb@{symbol}@{interval}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols, for example `BTCUSDT`</param>
        /// <param name="interval">The interval of the candles</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<MexcStreamKline>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to orderbook change updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/diffdepth-stream" /><br />
        /// Endpoint:<br />
        /// spot@public.aggre.depth.v3.api.pb@{interval}ms@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, Action<DataEvent<MexcStreamOrderBook>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to orderbook change updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/diffdepth-stream" /><br />
        /// Endpoint:<br />
        /// spot@public.aggre.depth.v3.api.pb@{interval}ms@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="updateInterval">Interval for updates, either 10 or 100 ms</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, int updateInterval, Action<DataEvent<MexcStreamOrderBook>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to orderbook change updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/diffdepth-stream" /><br />
        /// Endpoint:<br />
        /// spot@public.aggre.depth.v3.api.pb@{interval}ms@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols, for example `BTCUSDT`</param>
        /// <param name="updateInterval">Interval for updates, either 10 or 100 ms</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(IEnumerable<string> symbols, int updateInterval, Action<DataEvent<MexcStreamOrderBook>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to full orderbook updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/partial-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.limit.depth.v3.api.pb@{symbol}@{depth}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="depth">The depth of the book, 5, 10 or 20</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPartialOrderBookUpdatesAsync(string symbol, int depth, Action<DataEvent<MexcStreamOrderBook>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to full orderbook updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/partial-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// spot@public.limit.depth.v3.api.pb@{symbol}@{depth}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols, for example `BTCUSDT`</param>
        /// <param name="depth">The depth of the book, 5, 10 or 20</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPartialOrderBookUpdatesAsync(IEnumerable<string> symbols, int depth, Action<DataEvent<MexcStreamOrderBook>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to book ticker (best bid/ask) updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/individual-symbol-book-ticker-streamsbatch-aggregation" /><br />
        /// Endpoint:<br />
        /// spot@public.bookTicker.batch.v3.api.pb@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(string symbol, Action<DataEvent<MexcStreamBookTick>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to book ticker (best bid/ask) updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-market-streams/individual-symbol-book-ticker-streamsbatch-aggregation" /><br />
        /// Endpoint:<br />
        /// spot@public.bookTicker.batch.v3.api.pb@{symbol}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols, for example `BTCUSDT`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<MexcStreamBookTick>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini ticker updates for all symbols
        /// </summary>
        /// <param name="symbol">The symbol, for example `BTCUSDT`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMiniTickerUpdatesAsync(string symbol, Action<DataEvent<MexcMiniTickUpdate>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini ticker updates for all symbols
        /// </summary>
        /// <param name="symbols">The symbols, for example `BTCUSDT`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMiniTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<MexcMiniTickUpdate>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini ticker updates for all symbols
        /// </summary>
        /// <param name="symbols">The symbols, for example `BTCUSDT`</param>
        /// <param name="timeZone">The time zone for calculating the data. Either `24H` or a timezone like `UTC+2`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMiniTickerUpdatesAsync(IEnumerable<string> symbols, string? timeZone, Action<DataEvent<MexcMiniTickUpdate>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini ticker updates for all symbols
        /// </summary>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToAllMiniTickerUpdatesAsync(Action<DataEvent<MexcMiniTickUpdate[]>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini ticker updates for all symbols
        /// </summary>
        /// <param name="timeZone">The time zone for calculating the data. Either `24H` or a timezone like `UTC+2`</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToAllMiniTickerUpdatesAsync(string? timeZone, Action<DataEvent<MexcMiniTickUpdate[]>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to account balance updates. Listen key is automatically obtained by the client and will be renewed as needed
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/spot-account-update" /><br />
        /// Endpoint:<br />
        /// spot@private.account.v3.api.pb
        /// </para>
        /// </summary>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToAccountUpdatesAsync(Action<DataEvent<MexcAccountUpdate>> handler, CancellationToken ct = default);
        
        /// <summary>
        /// Subscribe to account balance updates. Prior to using this, the <see cref="IMexcRestClientSpotApiAccount.StartUserStreamAsync(CancellationToken)">restClient.SpotApi.Account.StartUserStreamAsync</see> method should be called to start the stream and obtaining a listen key.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/spot-account-update" /><br />
        /// Endpoint:<br />
        /// spot@private.account.v3.api.pb
        /// </para>
        /// </summary>
        /// <param name="listenKey">Listen key retrieved by the <see cref="IMexcRestClientSpotApiAccount.StartUserStreamAsync(CancellationToken)">restClient.SpotApi.Account.StartUserStreamAsync</see> method</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToAccountUpdatesAsync(string listenKey, Action<DataEvent<MexcAccountUpdate>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to account order updates. Listen key is automatically obtained by the client and will be renewed as needed
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/spot-account-orders" /><br />
        /// Endpoint:<br />
        /// spot@private.orders.v3.api.pb
        /// </para>
        /// </summary>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(Action<DataEvent<MexcUserOrderUpdate>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to account order updates. Prior to using this, the <see cref="IMexcRestClientSpotApiAccount.StartUserStreamAsync(CancellationToken)">restClient.SpotApi.Account.StartUserStreamAsync</see> method should be called to start the stream and obtaining a listen key.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/spot-account-orders" /><br />
        /// Endpoint:<br />
        /// spot@private.orders.v3.api.pb
        /// </para>
        /// </summary>
        /// <param name="listenKey">Listen key retrieved by the <see cref="IMexcRestClientSpotApiAccount.StartUserStreamAsync(CancellationToken)">restClient.SpotApi.Account.StartUserStreamAsync</see> method</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(string listenKey, Action<DataEvent<MexcUserOrderUpdate>> handler, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to account trade updates. Listen key is automatically obtained by the client and will be renewed as needed
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/spot-account-deals" /><br />
        /// Endpoint:<br />
        /// spot@private.deals.v3.api.pb
        /// </para>
        /// </summary>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(Action<DataEvent<MexcUserTradeUpdate>> handler, CancellationToken ct = default);
        
        /// <summary>
        /// Subscribe to account trade updates. Prior to using this, the <see cref="IMexcRestClientSpotApiAccount.StartUserStreamAsync(CancellationToken)">restClient.SpotApi.Account.StartUserStreamAsync</see> method should be called to start the stream and obtaining a listen key.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.mexc.com/api-docs/spot-v3/websocket-user-data-streams/spot-account-deals" /><br />
        /// Endpoint:<br />
        /// spot@private.deals.v3.api.pb
        /// </para>
        /// </summary>
        /// <param name="listenKey">Listen key retrieved by the <see cref="IMexcRestClientSpotApiAccount.StartUserStreamAsync(CancellationToken)">restClient.SpotApi.Account.StartUserStreamAsync</see> method</param>
        /// <param name="handler">Data handler</param>
        /// <param name="ct">Cancellation token</param>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(string listenKey, Action<DataEvent<MexcUserTradeUpdate>> handler, CancellationToken ct = default);
    }
}
