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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DescribeUserRolesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The number limit of enumerated user roles.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// The offset for starting enumeration. 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Fuzzy enumeration by arn.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fuzzy")]
        public string Fuzzy{ get; set; }

        /// <summary>
        /// The field for sorting the returned results.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public string SortBy{ get; set; }

        /// <summary>
        /// The sorting order, descending or ascending, such as `desc`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sorting")]
        public string Sorting{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public long? IsDefault{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Fuzzy", this.Fuzzy);
            this.SetParamSimple(map, prefix + "SortBy", this.SortBy);
            this.SetParamSimple(map, prefix + "Sorting", this.Sorting);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
        }
    }
}

