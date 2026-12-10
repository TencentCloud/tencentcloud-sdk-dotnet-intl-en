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

    public class CcnRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The ID of the routing policy
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteId")]
        public string RouteId{ get; set; }

        /// <summary>
        /// Destination
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationCidrBlock")]
        public string DestinationCidrBlock{ get; set; }

        /// <summary>
        /// The type of the next hop (associated instance type). Available types: VPC, DIRECTCONNECT
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// The next hop (associated instance)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// The name of the next hop (associated instance name)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// The region of the next hop (the region of the associated instance)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceRegion")]
        public string InstanceRegion{ get; set; }

        /// <summary>
        /// Update Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Whether the route is enabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// The UIN (root account) to which the associated instance belongs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceUin")]
        public string InstanceUin{ get; set; }

        /// <summary>
        /// Additional status of the route
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraState")]
        public string ExtraState{ get; set; }

        /// <summary>
        /// Whether it is a dynamic route
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsBgp")]
        public bool? IsBgp{ get; set; }

        /// <summary>
        /// Route priority
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoutePriority")]
        public ulong? RoutePriority{ get; set; }

        /// <summary>
        /// Next hop port name (associated instance’s port name)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceExtraName")]
        public string InstanceExtraName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RouteId", this.RouteId);
            this.SetParamSimple(map, prefix + "DestinationCidrBlock", this.DestinationCidrBlock);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "InstanceRegion", this.InstanceRegion);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "InstanceUin", this.InstanceUin);
            this.SetParamSimple(map, prefix + "ExtraState", this.ExtraState);
            this.SetParamSimple(map, prefix + "IsBgp", this.IsBgp);
            this.SetParamSimple(map, prefix + "RoutePriority", this.RoutePriority);
            this.SetParamSimple(map, prefix + "InstanceExtraName", this.InstanceExtraName);
        }
    }
}

