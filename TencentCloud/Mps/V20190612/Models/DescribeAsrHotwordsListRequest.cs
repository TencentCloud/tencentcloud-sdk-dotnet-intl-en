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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class DescribeAsrHotwordsListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Parameter for querying by hotword lexicon ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HotwordsId")]
        public string HotwordsId{ get; set; }

        /// <summary>
        /// Parameter for querying by hotword lexicon name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Pagination offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number of returned entries. All hotword lexicons are returned by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Hotword lexicon sort order
        /// 
        /// 0: ascending (default)
        /// 1: descending
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderType")]
        public ulong? OrderType{ get; set; }

        /// <summary>
        /// Sorts by a certain field. By default, sorts by creation time. Using an illegal field is deemed as the default.
        /// 
        /// - CreateTime: sort by creation time
        /// -UpdateTime: Update time sorting
        /// -Name: Sort by hotword lexicon name.
        /// - WordCount: sort by the number of hotwords
        /// - HotwordsId: sort by hotword lexicon ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// 0: temporary hotword; 1 file-based hotword.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Types")]
        public ulong?[] Types{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HotwordsId", this.HotwordsId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "OrderType", this.OrderType);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamArraySimple(map, prefix + "Types.", this.Types);
        }
    }
}

