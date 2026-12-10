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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class AgentProcedureDebugging : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Model thinking content.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// The specific text content to be displayed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayContent")]
        public string DisplayContent{ get; set; }

        /// <summary>
        /// Display type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayType")]
        public ulong? DisplayType{ get; set; }

        /// <summary>
        /// Index displayed by the search engine.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuoteInfos")]
        public QuoteInfo[] QuoteInfos{ get; set; }

        /// <summary>
        /// Specific reference source.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("References")]
        public AgentReference[] References{ get; set; }

        /// <summary>
        /// Display the ongoing status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayStatus")]
        public string DisplayStatus{ get; set; }

        /// <summary>
        /// URL of cloud desktop.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SandboxUrl")]
        public string SandboxUrl{ get; set; }

        /// <summary>
        /// URL opened through the browser in cloud desktop.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayUrl")]
        public string DisplayUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "DisplayContent", this.DisplayContent);
            this.SetParamSimple(map, prefix + "DisplayType", this.DisplayType);
            this.SetParamArrayObj(map, prefix + "QuoteInfos.", this.QuoteInfos);
            this.SetParamArrayObj(map, prefix + "References.", this.References);
            this.SetParamSimple(map, prefix + "DisplayStatus", this.DisplayStatus);
            this.SetParamSimple(map, prefix + "SandboxUrl", this.SandboxUrl);
            this.SetParamSimple(map, prefix + "DisplayUrl", this.DisplayUrl);
        }
    }
}

