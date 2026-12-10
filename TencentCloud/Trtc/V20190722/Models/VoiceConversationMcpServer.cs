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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class VoiceConversationMcpServer : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>The unique mcp identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Endpoint URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// <p>Request timeout in ms. Default: 5000. This value should not exceed 30000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>Custom request headers, such as authentication information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public KeyValueItem[] Headers{ get; set; }

        /// <summary>
        /// <p>Allowlist of tools that can be used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolList")]
        public string[] ToolList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
            this.SetParamArraySimple(map, prefix + "ToolList.", this.ToolList);
        }
    }
}

