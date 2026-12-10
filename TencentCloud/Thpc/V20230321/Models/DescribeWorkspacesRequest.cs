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

namespace TencentCloud.Thpc.V20230321.Models
{
    using System.Collections.Generic;

    public class DescribeWorkspacesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>List of cluster IDs. This parameter can be used to specify the list of clusters to query.<br>If this parameter is not specified, information of clusters within the Limit quantity is returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceIds")]
        public string[] SpaceIds{ get; set; }

        /// <summary>
        /// <p>Offset. Default value: 0. For more information about <code>Offset</code>, see the relevant section in API <a href="https://www.tencentcloud.com/document/api/213/15688?from_cn_redirect=1">Overview</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>Number of returned results. Default value: 20. Maximum value: 100. For more information about <code>Limit</code>, see the relevant section in API <a href="https://www.tencentcloud.com/document/api/213/15688?from_cn_redirect=1">Overview</a>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <ul>   <li>     <strong>zone</strong>     <p style="padding-left: 30px;">Filter by <strong>AZ</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>space-id</strong>     <p style="padding-left: 30px;">Filter by <strong>workspace instance ID</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>cvm-instance-id</strong>     <p style="padding-left: 30px;">Filter by <strong>CVM instance ID</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>space-state</strong>     <p style="padding-left: 30px;">Filter by <strong>workspace status</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>space-name</strong>     <p style="padding-left: 30px;">Filter by <strong>workspace alias</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>space-charge-type</strong>     <p style="padding-left: 30px;">Filter by <strong>workspace instance billing mode</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>tag-key</strong>     <p style="padding-left: 30px;">Filter by <strong>tag key</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li>     <li>     <strong>tag-value</strong>     <p style="padding-left: 30px;">Filter by <strong>tag value</strong>.</p>     <p style="padding-left: 30px;">Type: String</p>     <p style="padding-left: 30px;">Required: No</p></li> </ul> <p style="padding-left: 30px;">The maximum number of <code>Filters</code> per request is 10, and the maximum number of <code>Filter.Values</code> is 5.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SpaceIds.", this.SpaceIds);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

