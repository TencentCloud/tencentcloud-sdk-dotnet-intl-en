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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ListSemanticModelsRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// This API is used to obtain the model list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public SemanticModelVO[] Models{ get; set; }

        /// <summary>
        /// Total number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// Page number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// Page size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// Total number of published items.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTotalCount")]
        public long? PublishTotalCount{ get; set; }

        /// <summary>
        /// Total number of offline items.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableTotalCount")]
        public long? DisableTotalCount{ get; set; }

        /// <summary>
        /// Total number of pages that meet the query conditions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPageNumber")]
        public long? TotalPageNumber{ get; set; }

        /// <summary>
        /// Model list, which is the same as the Models field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public SemanticModelVO[] Items{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PublishTotalCount", this.PublishTotalCount);
            this.SetParamSimple(map, prefix + "DisableTotalCount", this.DisableTotalCount);
            this.SetParamSimple(map, prefix + "TotalPageNumber", this.TotalPageNumber);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
        }
    }
}

