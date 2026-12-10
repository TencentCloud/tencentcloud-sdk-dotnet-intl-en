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

namespace TencentCloud.Alb.V20251030.Models
{
    using System.Collections.Generic;

    public class ModifyLoadBalancerAddressTypeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Target network type. Value:
        /// - **Internet** (public network)
        /// A load balancing instance is assigned a public network IP address, and the domain name (DNS) is parsed to the public network IP. It can be directly accessed via the public network and is suitable for business scenarios that provide external services.
        /// - **Intranet** (private network)
        /// Load balancing instances are assigned only private IP addresses, and the domain name (DNS) resolves to the private IP. Access is supported only within the private network environment of the VPC to which the load balancing instance belongs. This is suitable for internal business or scenarios with high security requirements.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressType")]
        public string AddressType{ get; set; }

        /// <summary>
        /// CLB instance ID. The format is alb- followed by 8 alphanumeric characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerId")]
        public string LoadBalancerId{ get; set; }

        /// <summary>
        /// Bandwidth package ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthPackageId")]
        public string BandwidthPackageId{ get; set; }

        /// <summary>
        /// Whether to only precheck this request. Parameter Value:
        /// - **true**: Send a check request without updating the network type of the instance. Check items include whether required parameters are filled in, request format, and service limits. If the check fails, return the corresponding error. If the check passes, return the error code `DryRunOperation`.
        /// - **false** (default value): Send a normal request, return HTTP 2xx status code after check, and directly perform the operation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DryRun")]
        public bool? DryRun{ get; set; }

        /// <summary>
        /// Availability zone and subnet mapping structure.
        /// If the current region supports 2 or more AZs, a minimum of 2 AZs is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneMappings")]
        public ZoneMappingsItem[] ZoneMappings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AddressType", this.AddressType);
            this.SetParamSimple(map, prefix + "LoadBalancerId", this.LoadBalancerId);
            this.SetParamSimple(map, prefix + "BandwidthPackageId", this.BandwidthPackageId);
            this.SetParamSimple(map, prefix + "DryRun", this.DryRun);
            this.SetParamArrayObj(map, prefix + "ZoneMappings.", this.ZoneMappings);
        }
    }
}

