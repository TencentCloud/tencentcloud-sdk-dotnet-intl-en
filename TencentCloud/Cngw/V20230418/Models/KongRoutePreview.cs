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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class KongRoutePreview : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Service ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>Service name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>List of request methods.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Methods")]
        public string[] Methods{ get; set; }

        /// <summary>
        /// <p>List of route Paths.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Paths")]
        public string[] Paths{ get; set; }

        /// <summary>
        /// <p>List of route Hosts.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hosts")]
        public string[] Hosts{ get; set; }

        /// <summary>
        /// <p>Protocol list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocols")]
        public string[] Protocols{ get; set; }

        /// <summary>
        /// <p>Whether to retain the Host header.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreserveHost")]
        public bool? PreserveHost{ get; set; }

        /// <summary>
        /// <p>HTTPS redirect status code.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsRedirectStatusCode")]
        public long? HttpsRedirectStatusCode{ get; set; }

        /// <summary>
        /// <p>Whether to remove the path prefix.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StripPath")]
        public bool? StripPath{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>Force https redirect.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceHttps")]
        [System.Obsolete]
        public bool? ForceHttps{ get; set; }

        /// <summary>
        /// <p>Service name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>Service ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceID")]
        public string ServiceID{ get; set; }

        /// <summary>
        /// <p>Destination port.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationPorts")]
        public ulong?[] DestinationPorts{ get; set; }

        /// <summary>
        /// <p>headers</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public KVMapping[] Headers{ get; set; }

        /// <summary>
        /// <p>Whether to cache the request body. Default value: true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestBuffering")]
        public bool? RequestBuffering{ get; set; }

        /// <summary>
        /// <p>Whether to cache the response body. Default value: true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseBuffering")]
        public bool? ResponseBuffering{ get; set; }

        /// <summary>
        /// <p>Regular expression priority.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegexPriority")]
        public long? RegexPriority{ get; set; }

        /// <summary>
        /// <p>Query string parameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryStringParameters")]
        public KVMapping[] QueryStringParameters{ get; set; }

        /// <summary>
        /// <p>Route source.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteSource")]
        public string RouteSource{ get; set; }

        /// <summary>
        /// <p>Business tags bound to the user (route/service tag grouping capability, excluding Kong internal tags). If no tags are bound, this field is an empty array or is not returned. Associated requirement: Route/service tag grouping management.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public KongUserTagKV[] Tags{ get; set; }

        /// <summary>
        /// <p>Timeout period, in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// <p>Source of the route timeout configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutSource")]
        public string TimeoutSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Methods.", this.Methods);
            this.SetParamArraySimple(map, prefix + "Paths.", this.Paths);
            this.SetParamArraySimple(map, prefix + "Hosts.", this.Hosts);
            this.SetParamArraySimple(map, prefix + "Protocols.", this.Protocols);
            this.SetParamSimple(map, prefix + "PreserveHost", this.PreserveHost);
            this.SetParamSimple(map, prefix + "HttpsRedirectStatusCode", this.HttpsRedirectStatusCode);
            this.SetParamSimple(map, prefix + "StripPath", this.StripPath);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ForceHttps", this.ForceHttps);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ServiceID", this.ServiceID);
            this.SetParamArraySimple(map, prefix + "DestinationPorts.", this.DestinationPorts);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
            this.SetParamSimple(map, prefix + "RequestBuffering", this.RequestBuffering);
            this.SetParamSimple(map, prefix + "ResponseBuffering", this.ResponseBuffering);
            this.SetParamSimple(map, prefix + "RegexPriority", this.RegexPriority);
            this.SetParamArrayObj(map, prefix + "QueryStringParameters.", this.QueryStringParameters);
            this.SetParamSimple(map, prefix + "RouteSource", this.RouteSource);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "TimeoutSource", this.TimeoutSource);
        }
    }
}

