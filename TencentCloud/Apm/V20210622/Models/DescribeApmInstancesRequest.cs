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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class DescribeApmInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ApmTag[] Tags{ get; set; }

        /// <summary>
        /// Filters by business system name, and fuzzy search is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Filters by business system ID, and fuzzy search is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Filter by business system id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// Whether to query the official demo business system (0 = non-demo business system, 1 = demo business system, default is 0).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DemoInstanceFlag")]
        public long? DemoInstanceFlag{ get; set; }

        /// <summary>
        /// Whether to query all regional business systems (0 = do not query all regions, 1 = query all regions, default is 0).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllRegionsFlag")]
        public long? AllRegionsFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "DemoInstanceFlag", this.DemoInstanceFlag);
            this.SetParamSimple(map, prefix + "AllRegionsFlag", this.AllRegionsFlag);
        }
    }
}

