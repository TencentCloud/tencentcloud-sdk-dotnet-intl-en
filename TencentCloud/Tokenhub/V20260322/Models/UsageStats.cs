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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class UsageStats : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>[tokens / apikey_usage family] Total tokens within a time period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalToken")]
        public long? TotalToken{ get; set; }

        /// <summary>
        /// <p>[tokens / apikey_usage family] Total input tokens within a time period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTotalToken")]
        public long? InputTotalToken{ get; set; }

        /// <summary>
        /// <p>[tokens / apikey_usage family] Total output tokens within a time period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTotalToken")]
        public long? OutputTotalToken{ get; set; }

        /// <summary>
        /// <p>[tokens / apikey_usage family] Cumulative read cache tokens within a time period (cache hit part). Note: CacheTotalToken is a subset of InputTotalToken (included).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheTotalToken")]
        public long? CacheTotalToken{ get; set; }

        /// <summary>
        /// <p>Cumulative online search requests within a time period [search family]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchRequestCount")]
        public long? SearchRequestCount{ get; set; }

        /// <summary>
        /// <p>Cumulative search engine call count within a time period</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchCount")]
        public long? SearchCount{ get; set; }

        /// <summary>
        /// <p>Cumulative request count within a time period [apikey_usage family]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestCount")]
        public long? RequestCount{ get; set; }

        /// <summary>
        /// <p>Cumulative failed requests within a time period [apikey_usage family]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestFailCount")]
        public long? RequestFailCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalToken", this.TotalToken);
            this.SetParamSimple(map, prefix + "InputTotalToken", this.InputTotalToken);
            this.SetParamSimple(map, prefix + "OutputTotalToken", this.OutputTotalToken);
            this.SetParamSimple(map, prefix + "CacheTotalToken", this.CacheTotalToken);
            this.SetParamSimple(map, prefix + "SearchRequestCount", this.SearchRequestCount);
            this.SetParamSimple(map, prefix + "SearchCount", this.SearchCount);
            this.SetParamSimple(map, prefix + "RequestCount", this.RequestCount);
            this.SetParamSimple(map, prefix + "RequestFailCount", this.RequestFailCount);
        }
    }
}

