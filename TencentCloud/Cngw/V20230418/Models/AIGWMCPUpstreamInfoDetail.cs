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

    public class AIGWMCPUpstreamInfoDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Registry source ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// <p>Registry source name. This parameter is not required in the request and is only returned in the response.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceName")]
        public string SourceName{ get; set; }

        /// <summary>
        /// <p>Namespace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>Service id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MCPServerId")]
        public string MCPServerId{ get; set; }

        /// <summary>
        /// <p>Protocol. This parameter is required when UpstreamType is Registry.</p><ul><li>http</li><li>https</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>Domain name or ip.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// <p>Port.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// <p>Service id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>Service name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>Service group.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroup")]
        public string ServiceGroup{ get; set; }

        /// <summary>
        /// <p>mcp endpoint</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MCPEndpoint")]
        public string MCPEndpoint{ get; set; }

        /// <summary>
        /// <p>SSE message path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageEndpoint")]
        public string MessageEndpoint{ get; set; }

        /// <summary>
        /// <p>TLS configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TLSConfig")]
        public AIGWUpstreamTLSConfig TLSConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "SourceName", this.SourceName);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "MCPServerId", this.MCPServerId);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ServiceGroup", this.ServiceGroup);
            this.SetParamSimple(map, prefix + "MCPEndpoint", this.MCPEndpoint);
            this.SetParamSimple(map, prefix + "MessageEndpoint", this.MessageEndpoint);
            this.SetParamObj(map, prefix + "TLSConfig.", this.TLSConfig);
        }
    }
}

