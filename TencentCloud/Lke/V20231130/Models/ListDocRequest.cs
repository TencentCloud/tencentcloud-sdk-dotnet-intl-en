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

    public class ListDocRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BotBizId")]
        public string BotBizId{ get; set; }

        /// <summary>
        /// Page number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public ulong? PageNumber{ get; set; }

        /// <summary>
        /// Quantity per page.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// Query content.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// Document status : 1: not generated; 2: generating; 3: generation successful; 4: generation failed; 5: deleting; 6: deleted successfully; 7: under review; 8: review failed; 9: review successful; 10: pending release; 11: releasing; 12: released; 13: learning; 14: learning failed; 15: updating; 16: update failed; 17: parsing; 18: parsing failed; 19: import failed; 20: expired; 21: excessive invalid; 22: excessive invalid recovered.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long?[] Status{ get; set; }

        /// <summary>
        /// Query type: filename - document; attribute - label.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryType")]
        public string QueryType{ get; set; }

        /// <summary>
        /// Category ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CateBizId")]
        public string CateBizId{ get; set; }

        /// <summary>
        /// File type classification and filtering.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileTypes")]
        public string[] FileTypes{ get; set; }

        /// <summary>
        /// Document list filter flag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterFlag")]
        public DocFilterFlag[] FilterFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BotBizId", this.BotBizId);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamSimple(map, prefix + "QueryType", this.QueryType);
            this.SetParamSimple(map, prefix + "CateBizId", this.CateBizId);
            this.SetParamArraySimple(map, prefix + "FileTypes.", this.FileTypes);
            this.SetParamArrayObj(map, prefix + "FilterFlag.", this.FilterFlag);
        }
    }
}

