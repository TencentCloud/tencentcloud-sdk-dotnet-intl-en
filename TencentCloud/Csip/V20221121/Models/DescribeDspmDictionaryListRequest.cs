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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeDspmDictionaryListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Dictionary type (RootCategory: level-1 category, IdentifyRule: sensitive identification data item)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictType")]
        public string DictType{ get; set; }

        /// <summary>
        /// <p>Group account member id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Filter criteria</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public WhereFilter[] Filters{ get; set; }

        /// <summary>
        /// <p>Operation source: null/dspm=database risk monitoring entry, cos=object storage risk monitoring entry</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationSource")]
        public string OperationSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DictType", this.DictType);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "OperationSource", this.OperationSource);
        }
    }
}

