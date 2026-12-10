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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class Bundle : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Package ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleId")]
        public string BundleId{ get; set; }

        /// <summary>
        /// Memory size in GB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// System disk type.
        /// Values: 
        /// <li>`CLOUD_SSD`: SSD cloud disks</li><li>`CLOUD_PREMIUM`: Premium cloud disks</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskType")]
        public string SystemDiskType{ get; set; }

        /// <summary>
        /// System disk size in GB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskSize")]
        public long? SystemDiskSize{ get; set; }

        /// <summary>
        /// Monthly network traffic in GB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonthlyTraffic")]
        public long? MonthlyTraffic{ get; set; }

        /// <summary>
        /// Whether Linux/Unix is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportLinuxUnixPlatform")]
        public bool? SupportLinuxUnixPlatform{ get; set; }

        /// <summary>
        /// Whether Windows is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportWindowsPlatform")]
        public bool? SupportWindowsPlatform{ get; set; }

        /// <summary>
        /// Current package unit price information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public Price Price{ get; set; }

        /// <summary>
        /// Number of CPU cores.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPU")]
        public long? CPU{ get; set; }

        /// <summary>
        /// Peak bandwidth in Mbps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetMaxBandwidthOut")]
        public ulong? InternetMaxBandwidthOut{ get; set; }

        /// <summary>
        /// Network billing mode.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetChargeType")]
        public string InternetChargeType{ get; set; }

        /// <summary>
        /// Package sale status. Valid values: AVAILABLE, SOLD_OUT
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleSalesState")]
        public string BundleSalesState{ get; set; }

        /// <summary>
        /// Package type.
        /// Value range:.
        /// <Li>GENERAL_BUNDLE: general.</li>.
        /// <Li>STORAGE_BUNDLE: storage type</li>.
        /// <Li>ENTERPRISE_BUNDLE: enterprise type</li>.
        /// <Li>EXCLUSIVE_BUNDLE: exclusive</li>.
        /// <Li>BEFAST_BUNDLE: beefast bundle</li>.
        /// <Li>STARTER_BUNDLE: entry-level.</li>.
        /// <Li>CAREFREE_BUNDLE: carefree</li>.
        /// <Li>RAZOR_SPEED_BUNDLE: razor speed bundle</li>.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleType")]
        public string BundleType{ get; set; }

        /// <summary>
        /// Package type description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleTypeDescription")]
        public string BundleTypeDescription{ get; set; }

        /// <summary>
        /// Package tag.
        /// Valid values:
        /// "ACTIVITY": promotional package
        /// "NORMAL": regular package
        /// "CAREFREE": carefree package
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BundleDisplayLabel")]
        public string BundleDisplayLabel{ get; set; }

        /// <summary>
        /// Whether the traffic volume is unlimited.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficUnlimited")]
        public bool? TrafficUnlimited{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BundleId", this.BundleId);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "SystemDiskType", this.SystemDiskType);
            this.SetParamSimple(map, prefix + "SystemDiskSize", this.SystemDiskSize);
            this.SetParamSimple(map, prefix + "MonthlyTraffic", this.MonthlyTraffic);
            this.SetParamSimple(map, prefix + "SupportLinuxUnixPlatform", this.SupportLinuxUnixPlatform);
            this.SetParamSimple(map, prefix + "SupportWindowsPlatform", this.SupportWindowsPlatform);
            this.SetParamObj(map, prefix + "Price.", this.Price);
            this.SetParamSimple(map, prefix + "CPU", this.CPU);
            this.SetParamSimple(map, prefix + "InternetMaxBandwidthOut", this.InternetMaxBandwidthOut);
            this.SetParamSimple(map, prefix + "InternetChargeType", this.InternetChargeType);
            this.SetParamSimple(map, prefix + "BundleSalesState", this.BundleSalesState);
            this.SetParamSimple(map, prefix + "BundleType", this.BundleType);
            this.SetParamSimple(map, prefix + "BundleTypeDescription", this.BundleTypeDescription);
            this.SetParamSimple(map, prefix + "BundleDisplayLabel", this.BundleDisplayLabel);
            this.SetParamSimple(map, prefix + "TrafficUnlimited", this.TrafficUnlimited);
        }
    }
}

