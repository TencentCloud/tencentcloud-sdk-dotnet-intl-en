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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeTrafficMirrorsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Collection of traffic mirroring instance IDs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorIds")]
        public string[] TrafficMirrorIds{ get; set; }

        /// <summary>
        /// Traffic mirroring query filtering and adjustment.
        /// vpc-id: VPC instance ID, for example: vpc-f49l6u0z.
        /// traffic-mirror-id: traffic mirroring instance ID.
        /// Traffic-Mirror-Name: traffic mirroring name.
        /// tag-key: filters according to the tag key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter Filters{ get; set; }

        /// <summary>
        /// Offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number of returns. Default value: 20. Maximum value: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "TrafficMirrorIds.", this.TrafficMirrorIds);
            this.SetParamObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

