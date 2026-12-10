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

    public class DescribeWorkGroupInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Working group IDs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkGroupId")]
        public long? WorkGroupId{ get; set; }

        /// <summary>
        /// Types of queried information. User: user information; DataAuth: data permissions; EngineAuth: engine permissions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Filter criteria that are queried
        /// 
        /// When the type is User, the fuzzy search is supported as the key is user-name.
        /// 
        /// When the type is DataAuth, the keys supported are:
        /// 
        /// policy-type: types of permissions;
        /// 
        /// policy-source: data sources;
        /// 
        /// data-name: fuzzy search of the database and table.
        /// 
        /// When the type is EngineAuth, the keys supported are:
        /// 
        /// policy-type: types of permissions;
        /// 
        /// policy-source: data sources;
        /// 
        /// engine-name: fuzzy search of the database and table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Sort fields.
        /// 
        /// When the type is User, create-time and user-name are supported.
        /// 
        /// When the type is DataAuth, create-time is supported.
        /// 
        /// When the type is EngineAuth, create-time is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public string SortBy{ get; set; }

        /// <summary>
        /// Sorting methods: desc means in order; asc means in reverse order; it is asc by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sorting")]
        public string Sorting{ get; set; }

        /// <summary>
        /// Quantity of returns. It is 20 by default, and the maximum value is 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Offset, which is 0 by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkGroupId", this.WorkGroupId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "SortBy", this.SortBy);
            this.SetParamSimple(map, prefix + "Sorting", this.Sorting);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

