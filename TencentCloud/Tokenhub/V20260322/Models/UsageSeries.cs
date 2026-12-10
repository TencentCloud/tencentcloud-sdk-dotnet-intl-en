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

    public class UsageSeries : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Amount of total tokens used within a time period in JSON string form, for example, <code>&quot;[12,null,15]&quot;</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalToken")]
        public string TotalToken{ get; set; }

        /// <summary>
        /// <p>Amount of input tokens used within a time period in JSON string form, for example, <code>&quot;[7,null,9]&quot;</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTotalToken")]
        public string InputTotalToken{ get; set; }

        /// <summary>
        /// <p>Amount of output tokens used within a time period in JSON string form, for example, <code>&quot;[5,null,6]&quot;</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTotalToken")]
        public string OutputTotalToken{ get; set; }

        /// <summary>
        /// <p>Read cache token count usage of the tokens family in JSON string form within a time period, for example, <code>&quot;[5,null,6]&quot;</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheTotalToken")]
        public string CacheTotalToken{ get; set; }

        /// <summary>
        /// <p>Usage of search requests in JSON string form within a time period, for example, <code>&quot;[5,null,6]&quot;</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchRequestCount")]
        public string SearchRequestCount{ get; set; }

        /// <summary>
        /// <p>Usage of search engine call count in JSON string form within a time period, for example, <code>&quot;[5,null,6]&quot;</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchCount")]
        public string SearchCount{ get; set; }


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
        }
    }
}

