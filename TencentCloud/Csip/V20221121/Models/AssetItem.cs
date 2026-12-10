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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AssetItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Tenant ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public ulong? AppID{ get; set; }

        /// <summary>
        /// <p>Cloud service provider</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Cloud vendor name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderName")]
        public string ProviderName{ get; set; }

        /// <summary>
        /// <p>Cloud Account ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountID")]
        public string CloudAccountID{ get; set; }

        /// <summary>
        /// <p>Cloud account name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAccountName")]
        public string CloudAccountName{ get; set; }

        /// <summary>
        /// <p>Asset ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetID")]
        public string AssetID{ get; set; }

        /// <summary>
        /// <p>Asset name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// <p>Asset type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>Asset type name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeName")]
        public string AssetTypeName{ get; set; }

        /// <summary>
        /// <p>Asset running state.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetStatus")]
        public string AssetStatus{ get; set; }

        /// <summary>
        /// <p>Whether it is exposed to the public network</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicExpose")]
        public ulong? PublicExpose{ get; set; }

        /// <summary>
        /// <p>Asset tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public AssetTag[] Tags{ get; set; }

        /// <summary>
        /// <p>Public ip address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIP")]
        public string PublicIP{ get; set; }

        /// <summary>
        /// <p>Private ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIP")]
        public string PrivateIP{ get; set; }

        /// <summary>
        /// <p>Public network domain</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDomain")]
        public string PublicDomain{ get; set; }

        /// <summary>
        /// <p>Private domain</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateDomain")]
        public string PrivateDomain{ get; set; }

        /// <summary>
        /// <p>Protection status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectStatus")]
        public ulong? ProtectStatus{ get; set; }

        /// <summary>
        /// <p>Number of risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public ulong? RiskCount{ get; set; }

        /// <summary>
        /// <p>Number of alarms.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmCount")]
        public ulong? AlarmCount{ get; set; }

        /// <summary>
        /// <p>Instance creation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>First sync time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstSyncTime")]
        public string FirstSyncTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Operating system name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsName")]
        public string OsName{ get; set; }

        /// <summary>
        /// <p>Total number of severe risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalRiskCount")]
        public ulong? CriticalRiskCount{ get; set; }

        /// <summary>
        /// <p>Total number of high risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighRiskCount")]
        public ulong? HighRiskCount{ get; set; }

        /// <summary>
        /// <p>Total number of medium risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumRiskCount")]
        public ulong? MediumRiskCount{ get; set; }

        /// <summary>
        /// <p>Total number of low risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowRiskCount")]
        public ulong? LowRiskCount{ get; set; }

        /// <summary>
        /// <p>Region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Region name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// <p>Asset unique ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetRID")]
        public string AssetRID{ get; set; }

        /// <summary>
        /// <p>CSC tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTags")]
        public CustomTag[] CustomTags{ get; set; }

        /// <summary>
        /// <p>Asset type icon</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconURL")]
        public string AssetTypeIconURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ProviderName", this.ProviderName);
            this.SetParamSimple(map, prefix + "CloudAccountID", this.CloudAccountID);
            this.SetParamSimple(map, prefix + "CloudAccountName", this.CloudAccountName);
            this.SetParamSimple(map, prefix + "AssetID", this.AssetID);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "AssetTypeName", this.AssetTypeName);
            this.SetParamSimple(map, prefix + "AssetStatus", this.AssetStatus);
            this.SetParamSimple(map, prefix + "PublicExpose", this.PublicExpose);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "PublicIP", this.PublicIP);
            this.SetParamSimple(map, prefix + "PrivateIP", this.PrivateIP);
            this.SetParamSimple(map, prefix + "PublicDomain", this.PublicDomain);
            this.SetParamSimple(map, prefix + "PrivateDomain", this.PrivateDomain);
            this.SetParamSimple(map, prefix + "ProtectStatus", this.ProtectStatus);
            this.SetParamSimple(map, prefix + "RiskCount", this.RiskCount);
            this.SetParamSimple(map, prefix + "AlarmCount", this.AlarmCount);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "FirstSyncTime", this.FirstSyncTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "OsName", this.OsName);
            this.SetParamSimple(map, prefix + "CriticalRiskCount", this.CriticalRiskCount);
            this.SetParamSimple(map, prefix + "HighRiskCount", this.HighRiskCount);
            this.SetParamSimple(map, prefix + "MediumRiskCount", this.MediumRiskCount);
            this.SetParamSimple(map, prefix + "LowRiskCount", this.LowRiskCount);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "AssetRID", this.AssetRID);
            this.SetParamArrayObj(map, prefix + "CustomTags.", this.CustomTags);
            this.SetParamSimple(map, prefix + "AssetTypeIconURL", this.AssetTypeIconURL);
        }
    }
}

