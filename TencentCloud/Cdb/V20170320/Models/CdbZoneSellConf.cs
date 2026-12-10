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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class CdbZoneSellConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// AZ status, which is used to indicate whether instances are purchasable. Valid values: `1` (purchasable), `3` (not purchasable), `4` (AZ not displayed)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// AZ name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// Whether it is a custom instance type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCustom")]
        public bool? IsCustom{ get; set; }

        /// <summary>
        /// Whether disaster recovery is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportDr")]
        public bool? IsSupportDr{ get; set; }

        /// <summary>
        /// Whether VPC is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportVpc")]
        public bool? IsSupportVpc{ get; set; }

        /// <summary>
        /// Maximum purchasable quantity of hourly billed instances
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HourInstanceSaleMaxNum")]
        public long? HourInstanceSaleMaxNum{ get; set; }

        /// <summary>
        /// Whether it is a default AZ
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefaultZone")]
        public bool? IsDefaultZone{ get; set; }

        /// <summary>
        /// Whether it is a BM zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsBm")]
        public bool? IsBm{ get; set; }

        /// <summary>
        /// Supported billing method. Valid values: `0` (yearly/monthly subscribed), `1` (hourly billed), `2` (pay-as-you-go)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayType")]
        public string[] PayType{ get; set; }

        /// <summary>
        /// Data replication type. Valid values: `0` (async), `1` (semi-sync), `2` (strong sync)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectMode")]
        public string[] ProtectMode{ get; set; }

        /// <summary>
        /// AZ name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Multi-AZ information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneConf")]
        public ZoneConf ZoneConf{ get; set; }

        /// <summary>
        /// Information of supported disaster recovery AZs
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrZone")]
        public string[] DrZone{ get; set; }

        /// <summary>
        /// Whether cross-AZ read-only access is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportRemoteRo")]
        public bool? IsSupportRemoteRo{ get; set; }

        /// <summary>
        /// Information of supported cross-AZ read-only zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteRoZone")]
        public string[] RemoteRoZone{ get; set; }

        /// <summary>
        /// AZ status, which is used to indicate whether dedicated instances are purchasable. Valid values: `1 (purchasable), `3` (not purchasable), `4` (AZ not displayed)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExClusterStatus")]
        public long? ExClusterStatus{ get; set; }

        /// <summary>
        /// Information of cross-AZ read-only zones supported by a dedicated instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExClusterRemoteRoZone")]
        public string[] ExClusterRemoteRoZone{ get; set; }

        /// <summary>
        /// AZ information of a multi-AZ deployed dedicated instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExClusterZoneConf")]
        public ZoneConf ExClusterZoneConf{ get; set; }

        /// <summary>
        /// Array of purchasable instance types. The value of `configIds` and `configs` have a one-to-one correspondence.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SellType")]
        public CdbSellType[] SellType{ get; set; }

        /// <summary>
        /// AZ ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public long? ZoneId{ get; set; }

        /// <summary>
        /// Whether IPv6 is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportIpv6")]
        public bool? IsSupportIpv6{ get; set; }

        /// <summary>
        /// Supported engine types for purchasable database
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string[] EngineType{ get; set; }

        /// <summary>
        /// Sales status of the cloud disk edition instance in the current availability zone. Possible returned values: 1-launched; 3-not available for sale; 4-not displayed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudNativeClusterStatus")]
        public long? CloudNativeClusterStatus{ get; set; }

        /// <summary>
        /// Cloud disk edition or single-node basic edition supported disk type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskTypeConf")]
        public DiskTypeConfigItem[] DiskTypeConf{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "IsCustom", this.IsCustom);
            this.SetParamSimple(map, prefix + "IsSupportDr", this.IsSupportDr);
            this.SetParamSimple(map, prefix + "IsSupportVpc", this.IsSupportVpc);
            this.SetParamSimple(map, prefix + "HourInstanceSaleMaxNum", this.HourInstanceSaleMaxNum);
            this.SetParamSimple(map, prefix + "IsDefaultZone", this.IsDefaultZone);
            this.SetParamSimple(map, prefix + "IsBm", this.IsBm);
            this.SetParamArraySimple(map, prefix + "PayType.", this.PayType);
            this.SetParamArraySimple(map, prefix + "ProtectMode.", this.ProtectMode);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamObj(map, prefix + "ZoneConf.", this.ZoneConf);
            this.SetParamArraySimple(map, prefix + "DrZone.", this.DrZone);
            this.SetParamSimple(map, prefix + "IsSupportRemoteRo", this.IsSupportRemoteRo);
            this.SetParamArraySimple(map, prefix + "RemoteRoZone.", this.RemoteRoZone);
            this.SetParamSimple(map, prefix + "ExClusterStatus", this.ExClusterStatus);
            this.SetParamArraySimple(map, prefix + "ExClusterRemoteRoZone.", this.ExClusterRemoteRoZone);
            this.SetParamObj(map, prefix + "ExClusterZoneConf.", this.ExClusterZoneConf);
            this.SetParamArrayObj(map, prefix + "SellType.", this.SellType);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "IsSupportIpv6", this.IsSupportIpv6);
            this.SetParamArraySimple(map, prefix + "EngineType.", this.EngineType);
            this.SetParamSimple(map, prefix + "CloudNativeClusterStatus", this.CloudNativeClusterStatus);
            this.SetParamArrayObj(map, prefix + "DiskTypeConf.", this.DiskTypeConf);
        }
    }
}

