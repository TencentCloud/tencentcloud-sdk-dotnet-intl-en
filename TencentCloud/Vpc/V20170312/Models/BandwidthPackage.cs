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

    public class BandwidthPackage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The unique ID of the bandwidth package.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthPackageId")]
        public string BandwidthPackageId{ get; set; }

        /// <summary>
        /// Bandwidth package type, includes:
        /// <li>BGP: General BGP bandwidth package</li>
        /// <li>HIGH_QUALITY_BGP: Dedicated BGP bandwidth package</li>
        /// <li>ANYCAST: AIA BGP bandwidth package</li>
        /// <li>SINGLEISP_CMCC: CMCC bandwidth package</li>
        /// <li>SINGLEISP_CTCC: CTCC bandwidth package</li>
        /// <li>SINGLEISP_CUCC: CUCC bandwidth package</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }

        /// <summary>
        /// Bandwidth package billing type, includes:
        /// <li>ENHANCED95_POSTPAID_BY_MONTH: Pay-as-you-go - Enhanced 95th percentile</li>
        /// <li>PRIMARY_TRAFFIC_POSTPAID_BY_HOUR: Postpaid - Main Traffic Billing</li>
        /// <li>BANDWIDTH_POSTPAID_BY_DAY: General BGP, Pay-as-you-go - Bandwidth-based</li>
        /// <li>PEAK_BANDWIDTH_POSTPAID_BY_DAY: Static single-line, Pay-as-you-go - Daily billed</li>
        /// <li>TOP5_POSTPAID_BY_MONTH: Pay-as-you-go - Monthly top 5th, If you need to use this Bglling mode, please submit a ticket</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// The name of the bandwidth package.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthPackageName")]
        public string BandwidthPackageName{ get; set; }

        /// <summary>
        /// The creation time of the bandwidth package, which follows the `ISO8601` standard and uses `UTC` time in the format of `YYYY-MM-DDThh:mm:ssZ`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// The status of the bandwidth package. Valid values: 'CREATING', 'CREATED', 'DELETING', and 'DELETED'.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// The resource information of the bandwidth package.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSet")]
        public Resource[] ResourceSet{ get; set; }

        /// <summary>
        /// The limit of the bandwidth package in Mbps. The value '-1' indicates there is no limit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public long? Bandwidth{ get; set; }

        /// <summary>
        /// Network egress. It defaults to `center_egress1`. Valid values:
        /// center_egress1,center_egress2,center_egress3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Egress")]
        public string Egress{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BandwidthPackageId", this.BandwidthPackageId);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "BandwidthPackageName", this.BandwidthPackageName);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "ResourceSet.", this.ResourceSet);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "Egress", this.Egress);
        }
    }
}

