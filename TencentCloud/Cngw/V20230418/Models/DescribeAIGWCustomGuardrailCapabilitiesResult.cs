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

    public class DescribeAIGWCustomGuardrailCapabilitiesResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Minimum gateway version that supports this capability. Currently, it is 3.9.6.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinGatewayVersion")]
        public string MinGatewayVersion{ get; set; }

        /// <summary>
        /// <p>Business resource types that can be bound.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportedResourceTypes")]
        public string[] SupportedResourceTypes{ get; set; }

        /// <summary>
        /// <p>Protocol categories that the current control plane allows to bind, subject to the returned values. It does not mean that every protocol variant is available. Dify, Custom Agent, and Legacy SSE MCP are not open currently.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportedProtocols")]
        public string[] SupportedProtocols{ get; set; }

        /// <summary>
        /// <p>Audit directions that can be configured currently. Valid values: input and both.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportedDirections")]
        public string[] SupportedDirections{ get; set; }

        /// <summary>
        /// <p>Indicates whether streaming request and response review is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportsStreaming")]
        public bool? SupportsStreaming{ get; set; }

        /// <summary>
        /// <p>Indicates whether custom review response field mapping is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportsFieldMapping")]
        public bool? SupportsFieldMapping{ get; set; }

        /// <summary>
        /// <p>Default system block message.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultBlockMessage")]
        public string DefaultBlockMessage{ get; set; }

        /// <summary>
        /// <p>Maximum characters of the block message.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBlockMessageLength")]
        public long? MaxBlockMessageLength{ get; set; }

        /// <summary>
        /// <p>Capability limits/default values published by the control plane. They are not configuration objects that can be modified in the current request, nor are they values read from each DP in real time. Window size, concurrent review count, and other parameters are not exposed as policy API input parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limits")]
        public CustomGuardrailCapabilityLimits Limits{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MinGatewayVersion", this.MinGatewayVersion);
            this.SetParamArraySimple(map, prefix + "SupportedResourceTypes.", this.SupportedResourceTypes);
            this.SetParamArraySimple(map, prefix + "SupportedProtocols.", this.SupportedProtocols);
            this.SetParamArraySimple(map, prefix + "SupportedDirections.", this.SupportedDirections);
            this.SetParamSimple(map, prefix + "SupportsStreaming", this.SupportsStreaming);
            this.SetParamSimple(map, prefix + "SupportsFieldMapping", this.SupportsFieldMapping);
            this.SetParamSimple(map, prefix + "DefaultBlockMessage", this.DefaultBlockMessage);
            this.SetParamSimple(map, prefix + "MaxBlockMessageLength", this.MaxBlockMessageLength);
            this.SetParamObj(map, prefix + "Limits.", this.Limits);
        }
    }
}

