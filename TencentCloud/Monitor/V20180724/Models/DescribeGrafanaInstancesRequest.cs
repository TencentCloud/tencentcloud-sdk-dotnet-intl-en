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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribeGrafanaInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Offset for query
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// Number of items to be queried
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// Array of TCMG instance IDs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// TCMG instance name, which can be fuzzily matched by prefix.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Query status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public long?[] InstanceStatus{ get; set; }

        /// <summary>
        /// Array of tag filters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilters")]
        public PrometheusTag[] TagFilters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArraySimple(map, prefix + "InstanceStatus.", this.InstanceStatus);
            this.SetParamArrayObj(map, prefix + "TagFilters.", this.TagFilters);
        }
    }
}

