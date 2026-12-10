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

namespace TencentCloud.Vod.V20240718.Models
{
    using System.Collections.Generic;

    public class DescribeIncrementalMigrationStrategyInfosRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <b>Video-on-demand (VOD) [Professional Edition](https://www.tencentcloud.com/document/product/266/115396?from_cn_redirect=1) [application](https://www.tencentcloud.com/document/product/266/14574?from_cn_redirect=1) ID.</b>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// Filter criteria. The maximum of Filters.Values is `20`. If the length of Filters is `0`, there are no filter condition restrictions during queries. Detailed filter criteria: <li>BucketId<br>   Filter by [<strong>bucket id</strong>]<br>   Type: String<br>   Required: No<br></li><li>StrategyId<br>   Filter by [<strong>policy ID</strong>].<br>   Type: String<br>   Required: No</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// Sorting of returned results. Valid values of SortBy.Field: <li>UpdateTime: Creation time.</li>If left blank, the default value of SortBy.Field is `UpdateTime`, and the default value of SortBy.Order is `Desc`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public SortBy SortBy{ get; set; }

        /// <summary>
        /// Starting offset amount for pagination return. Default value: `0`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Number of records returned in pages. Default value is `20`. Maximum value is `100`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamObj(map, prefix + "SortBy.", this.SortBy);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

