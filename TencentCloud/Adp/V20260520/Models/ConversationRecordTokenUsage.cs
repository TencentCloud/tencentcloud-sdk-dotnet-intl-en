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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ConversationRecordTokenUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total input token count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public string InputTokens{ get; set; }

        /// <summary>
        /// <p>Total output token count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTokens")]
        public string OutputTokens{ get; set; }

        /// <summary>
        /// <p>Total token consumption</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public string TotalTokens{ get; set; }

        /// <summary>
        /// <p>Total number of cache hit tokens</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedTokens")]
        public string CachedTokens{ get; set; }

        /// <summary>
        /// <p>Total number of reasoning tokens</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasoningTokens")]
        public string ReasoningTokens{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "OutputTokens", this.OutputTokens);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
            this.SetParamSimple(map, prefix + "CachedTokens", this.CachedTokens);
            this.SetParamSimple(map, prefix + "ReasoningTokens", this.ReasoningTokens);
        }
    }
}

