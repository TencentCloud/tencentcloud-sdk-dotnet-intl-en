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

    public class ListQARequest : TencentCloud.Common.AbstractModel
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
        public long? PageNumber{ get; set; }

        /// <summary>
        /// Page size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// Query a question.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// Verification status (1: not verified 2: adopted 3: not adopted).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptStatus")]
        public long?[] AcceptStatus{ get; set; }

        /// <summary>
        /// Release status (2: pending release; 3: releasing; 4: released; 7: under review; 8: review failed; 9: under manual appeal; 11: manual appeal failed; 12: expired; 13: excessive invalid; 14: excessive invalid recovered).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleaseStatus")]
        public long?[] ReleaseStatus{ get; set; }

        /// <summary>
        /// Document ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocBizId")]
        public string DocBizId{ get; set; }

        /// <summary>
        /// Source (1: generated from document; 2: import in batches; 3: manually added).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public long? Source{ get; set; }

        /// <summary>
        /// Query an answer.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryAnswer")]
        public string QueryAnswer{ get; set; }

        /// <summary>
        /// Category ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CateBizId")]
        public string CateBizId{ get; set; }

        /// <summary>
        /// Q&A business ID list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaBizIds")]
        public string[] QaBizIds{ get; set; }

        /// <summary>
        /// Query type: filename; attribute label.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryType")]
        public string QueryType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BotBizId", this.BotBizId);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamArraySimple(map, prefix + "AcceptStatus.", this.AcceptStatus);
            this.SetParamArraySimple(map, prefix + "ReleaseStatus.", this.ReleaseStatus);
            this.SetParamSimple(map, prefix + "DocBizId", this.DocBizId);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "QueryAnswer", this.QueryAnswer);
            this.SetParamSimple(map, prefix + "CateBizId", this.CateBizId);
            this.SetParamArraySimple(map, prefix + "QaBizIds.", this.QaBizIds);
            this.SetParamSimple(map, prefix + "QueryType", this.QueryType);
        }
    }
}

