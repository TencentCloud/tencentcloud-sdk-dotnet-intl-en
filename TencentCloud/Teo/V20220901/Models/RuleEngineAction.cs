/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class RuleEngineAction : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Operation Name. The Name must correspond to the parameter structure. For example, if Name=Cache, CacheParameters is required.<li>Cache: node Cache TTL;</li><li>CacheKey: custom Cache Key;</li><li>CachePrefresh: Cache pre-refresh;</li><li>AccessURLRedirect: access URL redirection;</li><li>UpstreamURLRewrite: origin-pull URL rewrite;</li><li>QUIC: QUIC;</li><li>WebSocket: WebSocket;</li><li>Authentication: Token Authentication;</li><li>MaxAge: browser Cache TTL;</li><li>StatusCodeCache: status code Cache TTL;</li><li>OfflineCache: offline Cache;</li><li>SmartRouting: smart acceleration;</li><li>AdvancedOriginRouting: advanced origin optimization;</li><li>RangeOriginPull: range-based origin pull;</li><li>UpstreamHTTP2: HTTP2 origin pull;</li><li>HostHeader: Host Header rewrite;</li><li>ForceRedirectHTTPS: forced HTTPS redirect configuration for access protocol;</li><li>OriginPullProtocol: origin-pull HTTPS;</li><li>Compression: intelligent Compression configuration;</li><li>HSTS: HSTS;</li><li>ClientIPHeader: Header information configuration for storing client request IP;</li><li>OCSPStapling: OCSP stapling;</li><li>HTTP2: HTTP2 integration;</li><li>PostMaxSize: maximum limit configuration for streaming transmission of POST request upload files;</li><li>ClientIPCountry: carry the regional information of the client IP during origin-pull;</li><li>UpstreamFollowRedirect: origin-pull follow redirect parameter configuration;</li><li>UpstreamRequest: origin-pull request parameters;</li><li>Shield: origin server uninstallation configuration;</li><li>TLSConfig: SSL/TLS security;</li><li>ModifyOrigin: modify origin server;</li><li>SiteFailover: origin server fault migration;</li><li>HTTPUpstreamTimeout: Layer 7 origin pull timeout configuration;</li><li>HttpResponse: HTTP response;</li><li>ErrorPage: custom error page;</li><li>ModifyResponseHeader: modify HTTP node response Header;</li><li>ModifyRequestHeader: modify HTTP node request Header;</li><li>ResponseSpeedLimit: single connection download speed limit;</li><li>SetContentIdentifier: set content identifier;</li><li>Vary: Vary feature configuration;</li><li>ContentCompression: content Compression configuration;</li><li>OriginAuthentication: origin-pull Authentication configuration;</li><li>CustomAction: custom configuration.</li></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Node cache TTL configuration parameter. This parameter is required when Name is Cache.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheParameters")]
        public CacheParameters CacheParameters{ get; set; }

        /// <summary>
        /// <p>Custom Cache Key configuration parameter. When Name is CacheKey, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheKeyParameters")]
        public CacheKeyParameters CacheKeyParameters{ get; set; }

        /// <summary>
        /// <p>Cache pre-refresh configuration parameter. This parameter is required when Name value is CachePrefresh.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachePrefreshParameters")]
        public CachePrefreshParameters CachePrefreshParameters{ get; set; }

        /// <summary>
        /// <p>Access URL redirection configuration parameter. This parameter is required when Name is AccessURLRedirect.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessURLRedirectParameters")]
        public AccessURLRedirectParameters AccessURLRedirectParameters{ get; set; }

        /// <summary>
        /// <p>Origin-pull URL rewrite configuration parameter. This parameter is required if Name is UpstreamURLRewrite.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamURLRewriteParameters")]
        public UpstreamURLRewriteParameters UpstreamURLRewriteParameters{ get; set; }

        /// <summary>
        /// <p>QUIC configuration parameter. This parameter is required when the value of Name is QUIC.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QUICParameters")]
        public QUICParameters QUICParameters{ get; set; }

        /// <summary>
        /// <p>WebSocket configuration parameter. This parameter is required when Name is WebSocket.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebSocketParameters")]
        public WebSocketParameters WebSocketParameters{ get; set; }

        /// <summary>
        /// <p>Token authentication configuration parameter. When the value of Name is Authentication, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthenticationParameters")]
        public AuthenticationParameters AuthenticationParameters{ get; set; }

        /// <summary>
        /// <p>Browser cache TTL configuration parameter. This parameter is required when Name is MaxAge.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAgeParameters")]
        public MaxAgeParameters MaxAgeParameters{ get; set; }

        /// <summary>
        /// <p>Status code cache TTL configuration parameter. This parameter is required when Name is StatusCodeCache.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCodeCacheParameters")]
        public StatusCodeCacheParameters StatusCodeCacheParameters{ get; set; }

        /// <summary>
        /// <p>Offline cache configuration parameter. This parameter is required when Name value is OfflineCache.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineCacheParameters")]
        public OfflineCacheParameters OfflineCacheParameters{ get; set; }

        /// <summary>
        /// <p>Smart acceleration configuration parameter. This parameter is required when the value of Name is SmartRouting.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartRoutingParameters")]
        public SmartRoutingParameters SmartRoutingParameters{ get; set; }

        /// <summary>
        /// <p>Advanced origin-pull optimization configuration parameters. When the value of Name is AdvancedOriginRouting, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedOriginRoutingParameters")]
        public AdvancedOriginRoutingParameters AdvancedOriginRoutingParameters{ get; set; }

        /// <summary>
        /// <p>Range-based origin pull configuration parameter. This parameter is required when Name is RangeOriginPull.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RangeOriginPullParameters")]
        public RangeOriginPullParameters RangeOriginPullParameters{ get; set; }

        /// <summary>
        /// <p>HTTP2 origin-pull configuration parameter. This parameter is required if Name is UpstreamHTTP2.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamHTTP2Parameters")]
        public UpstreamHTTP2Parameters UpstreamHTTP2Parameters{ get; set; }

        /// <summary>
        /// <p>Host Header rewrite configuration parameters. When the value of Name is HostHeader, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostHeaderParameters")]
        public HostHeaderParameters HostHeaderParameters{ get; set; }

        /// <summary>
        /// <p>Access protocol forced HTTPS redirect configuration. This parameter is required when Name is ForceRedirectHTTPS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceRedirectHTTPSParameters")]
        public ForceRedirectHTTPSParameters ForceRedirectHTTPSParameters{ get; set; }

        /// <summary>
        /// <p>Origin-pull HTTPS configuration parameter. This is required if Name is OriginPullProtocol.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPullProtocolParameters")]
        public OriginPullProtocolParameters OriginPullProtocolParameters{ get; set; }

        /// <summary>
        /// <p>Intelligent compression configuration. This parameter is required when the value of Name is Compression.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressionParameters")]
        public CompressionParameters CompressionParameters{ get; set; }

        /// <summary>
        /// <p>HSTS configuration parameter. This parameter is required when the value of Name is HSTS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HSTSParameters")]
        public HSTSParameters HSTSParameters{ get; set; }

        /// <summary>
        /// <p>Header information configuration for storing client request IPs. This parameter is required when Name is ClientIPHeader.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIPHeaderParameters")]
        public ClientIPHeaderParameters ClientIPHeaderParameters{ get; set; }

        /// <summary>
        /// <p>OCSP stapling configuration parameter. This parameter is required when Name is OCSPStapling.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OCSPStaplingParameters")]
        public OCSPStaplingParameters OCSPStaplingParameters{ get; set; }

        /// <summary>
        /// <p>HTTP2 integration configuration parameter. This parameter is required when Name is HTTP2.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HTTP2Parameters")]
        public HTTP2Parameters HTTP2Parameters{ get; set; }

        /// <summary>
        /// <p>POST request upload file streaming transmission maximum limit configuration. When the value of Name is PostMaxSize, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostMaxSizeParameters")]
        public PostMaxSizeParameters PostMaxSizeParameters{ get; set; }

        /// <summary>
        /// <p>Configuration parameter for carrying the client IP region information during origin-pull. This parameter is required when the value of Name is ClientIPCountry.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientIPCountryParameters")]
        public ClientIPCountryParameters ClientIPCountryParameters{ get; set; }

        /// <summary>
        /// <p>Origin-pull follow redirect parameter configuration. When the value of Name is UpstreamFollowRedirect, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamFollowRedirectParameters")]
        public UpstreamFollowRedirectParameters UpstreamFollowRedirectParameters{ get; set; }

        /// <summary>
        /// <p>Origin-pull request parameter configuration parameter. This parameter is required when Name is UpstreamRequest.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamRequestParameters")]
        public UpstreamRequestParameters UpstreamRequestParameters{ get; set; }

        /// <summary>
        /// <p>Origin server uninstallation configuration parameter. This parameter is required when the value of Name is Shield.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShieldParameters")]
        public ShieldParameters ShieldParameters{ get; set; }

        /// <summary>
        /// <p>SSL/TLS security configuration parameter. This parameter is required when Name is TLSConfig.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSConfigParameters")]
        public TLSConfigParameters TLSConfigParameters{ get; set; }

        /// <summary>
        /// <p>Modify origin configuration parameters. When the value of Name is ModifyOrigin, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyOriginParameters")]
        public ModifyOriginParameters ModifyOriginParameters{ get; set; }

        /// <summary>
        /// <p>Origin server failover configuration parameter. This parameter is required when Name is SiteFailover.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SiteFailoverParameters")]
        public SiteFailoverParameters SiteFailoverParameters{ get; set; }

        /// <summary>
        /// <p>Layer 7 origin pull timeout configuration. This parameter is required when Name is HTTPUpstreamTimeout.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HTTPUpstreamTimeoutParameters")]
        public HTTPUpstreamTimeoutParameters HTTPUpstreamTimeoutParameters{ get; set; }

        /// <summary>
        /// <p>HTTP response configuration parameter. This parameter is required when Name is HttpResponse.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpResponseParameters")]
        public HTTPResponseParameters HttpResponseParameters{ get; set; }

        /// <summary>
        /// <p>Custom error page configuration parameter. This parameter is required when Name is ErrorPage.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorPageParameters")]
        public ErrorPageParameters ErrorPageParameters{ get; set; }

        /// <summary>
        /// <p>Modify HTTP node response header configuration parameters. This parameter is required when Name is ModifyResponseHeader.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyResponseHeaderParameters")]
        public ModifyResponseHeaderParameters ModifyResponseHeaderParameters{ get; set; }

        /// <summary>
        /// <p>Modify the HTTP node request header configuration parameter. This parameter is required if Name is ModifyRequestHeader.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyRequestHeaderParameters")]
        public ModifyRequestHeaderParameters ModifyRequestHeaderParameters{ get; set; }

        /// <summary>
        /// <p>Single connection download speed limit configuration parameter. This parameter is required when Name is ResponseSpeedLimit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseSpeedLimitParameters")]
        public ResponseSpeedLimitParameters ResponseSpeedLimitParameters{ get; set; }

        /// <summary>
        /// <p>Content identification configuration parameter. This parameter is required when the value of Name is SetContentIdentifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetContentIdentifierParameters")]
        public SetContentIdentifierParameters SetContentIdentifierParameters{ get; set; }

        /// <summary>
        /// <p>Vary feature configuration parameter. When the value of Name is Vary, this parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VaryParameters")]
        public VaryParameters VaryParameters{ get; set; }

        /// <summary>
        /// <p>Content compression configuration parameter. When the value of Name is ContentCompression, this parameter is required. This parameter is an allowlist feature. If needed, contact Tencent Cloud Engineers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentCompressionParameters")]
        public ContentCompressionParameters ContentCompressionParameters{ get; set; }

        /// <summary>
        /// <p>Origin authentication configuration parameter. When the value of Name is OriginAuthentication, this parameter is required. This parameter is an allowlist feature. If needed, contact Tencent Cloud Engineers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginAuthenticationParameters")]
        public OriginAuthenticationParameters OriginAuthenticationParameters{ get; set; }

        /// <summary>
        /// <p>Custom configuration operation parameter. This parameter is required when the value of Name is CustomAction.</p><p>You can get the list of currently supported custom configuration items through the returned value CustomActionSet of the DescribeAvailableCustomActionsForRuleEngine API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomActionParameters")]
        public CustomActionParameters CustomActionParameters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "CacheParameters.", this.CacheParameters);
            this.SetParamObj(map, prefix + "CacheKeyParameters.", this.CacheKeyParameters);
            this.SetParamObj(map, prefix + "CachePrefreshParameters.", this.CachePrefreshParameters);
            this.SetParamObj(map, prefix + "AccessURLRedirectParameters.", this.AccessURLRedirectParameters);
            this.SetParamObj(map, prefix + "UpstreamURLRewriteParameters.", this.UpstreamURLRewriteParameters);
            this.SetParamObj(map, prefix + "QUICParameters.", this.QUICParameters);
            this.SetParamObj(map, prefix + "WebSocketParameters.", this.WebSocketParameters);
            this.SetParamObj(map, prefix + "AuthenticationParameters.", this.AuthenticationParameters);
            this.SetParamObj(map, prefix + "MaxAgeParameters.", this.MaxAgeParameters);
            this.SetParamObj(map, prefix + "StatusCodeCacheParameters.", this.StatusCodeCacheParameters);
            this.SetParamObj(map, prefix + "OfflineCacheParameters.", this.OfflineCacheParameters);
            this.SetParamObj(map, prefix + "SmartRoutingParameters.", this.SmartRoutingParameters);
            this.SetParamObj(map, prefix + "AdvancedOriginRoutingParameters.", this.AdvancedOriginRoutingParameters);
            this.SetParamObj(map, prefix + "RangeOriginPullParameters.", this.RangeOriginPullParameters);
            this.SetParamObj(map, prefix + "UpstreamHTTP2Parameters.", this.UpstreamHTTP2Parameters);
            this.SetParamObj(map, prefix + "HostHeaderParameters.", this.HostHeaderParameters);
            this.SetParamObj(map, prefix + "ForceRedirectHTTPSParameters.", this.ForceRedirectHTTPSParameters);
            this.SetParamObj(map, prefix + "OriginPullProtocolParameters.", this.OriginPullProtocolParameters);
            this.SetParamObj(map, prefix + "CompressionParameters.", this.CompressionParameters);
            this.SetParamObj(map, prefix + "HSTSParameters.", this.HSTSParameters);
            this.SetParamObj(map, prefix + "ClientIPHeaderParameters.", this.ClientIPHeaderParameters);
            this.SetParamObj(map, prefix + "OCSPStaplingParameters.", this.OCSPStaplingParameters);
            this.SetParamObj(map, prefix + "HTTP2Parameters.", this.HTTP2Parameters);
            this.SetParamObj(map, prefix + "PostMaxSizeParameters.", this.PostMaxSizeParameters);
            this.SetParamObj(map, prefix + "ClientIPCountryParameters.", this.ClientIPCountryParameters);
            this.SetParamObj(map, prefix + "UpstreamFollowRedirectParameters.", this.UpstreamFollowRedirectParameters);
            this.SetParamObj(map, prefix + "UpstreamRequestParameters.", this.UpstreamRequestParameters);
            this.SetParamObj(map, prefix + "ShieldParameters.", this.ShieldParameters);
            this.SetParamObj(map, prefix + "TLSConfigParameters.", this.TLSConfigParameters);
            this.SetParamObj(map, prefix + "ModifyOriginParameters.", this.ModifyOriginParameters);
            this.SetParamObj(map, prefix + "SiteFailoverParameters.", this.SiteFailoverParameters);
            this.SetParamObj(map, prefix + "HTTPUpstreamTimeoutParameters.", this.HTTPUpstreamTimeoutParameters);
            this.SetParamObj(map, prefix + "HttpResponseParameters.", this.HttpResponseParameters);
            this.SetParamObj(map, prefix + "ErrorPageParameters.", this.ErrorPageParameters);
            this.SetParamObj(map, prefix + "ModifyResponseHeaderParameters.", this.ModifyResponseHeaderParameters);
            this.SetParamObj(map, prefix + "ModifyRequestHeaderParameters.", this.ModifyRequestHeaderParameters);
            this.SetParamObj(map, prefix + "ResponseSpeedLimitParameters.", this.ResponseSpeedLimitParameters);
            this.SetParamObj(map, prefix + "SetContentIdentifierParameters.", this.SetContentIdentifierParameters);
            this.SetParamObj(map, prefix + "VaryParameters.", this.VaryParameters);
            this.SetParamObj(map, prefix + "ContentCompressionParameters.", this.ContentCompressionParameters);
            this.SetParamObj(map, prefix + "OriginAuthenticationParameters.", this.OriginAuthenticationParameters);
            this.SetParamObj(map, prefix + "CustomActionParameters.", this.CustomActionParameters);
        }
    }
}

