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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class DescribeSecurityGroupRoutesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Specifies the routing information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceRoute")]
        public InstanceRoute InstanceRoute{ get; set; }

        /// <summary>
        /// Filter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public RouteFilter[] Filters{ get; set; }

        /// <summary>
        /// Specifies the pagination Offset. default is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Pagination Limit. default: 20.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Keyword. specifies fuzzy search by instance id, instance name, or vip.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchWord")]
        public string SearchWord{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "InstanceRoute.", this.InstanceRoute);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "SearchWord", this.SearchWord);
        }
    }
}

