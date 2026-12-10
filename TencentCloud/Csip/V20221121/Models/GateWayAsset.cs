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

    public class GateWayAsset : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Asset ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// Asset name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// Asset type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// VPC IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// Public IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// VPC id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// VPC Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// Tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public Tag[] Tag{ get; set; }

        /// <summary>
        /// Outbound peak bandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutboundPeakBandwidth")]
        public string OutboundPeakBandwidth{ get; set; }

        /// <summary>
        /// Inbound peak bandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InboundPeakBandwidth")]
        public string InboundPeakBandwidth{ get; set; }

        /// <summary>
        /// Cumulative Outbound Traffic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutboundCumulativeFlow")]
        public string OutboundCumulativeFlow{ get; set; }

        /// <summary>
        /// Cumulative Inbound Traffic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InboundCumulativeFlow")]
        public string InboundCumulativeFlow{ get; set; }

        /// <summary>
        /// Network attack
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkAttack")]
        public long? NetworkAttack{ get; set; }

        /// <summary>
        /// Exposed port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposedPort")]
        public long? ExposedPort{ get; set; }

        /// <summary>
        /// Exposed vulnerability
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposedVUL")]
        public long? ExposedVUL{ get; set; }

        /// <summary>
        /// Configuration risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigureRisk")]
        public long? ConfigureRisk{ get; set; }

        /// <summary>
        /// Creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Number of tasks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTask")]
        public long? ScanTask{ get; set; }

        /// <summary>
        /// Last scan time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }

        /// <summary>
        /// Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// IPv6 address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressIPV6")]
        public string AddressIPV6{ get; set; }

        /// <summary>
        /// Core or Not
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCore")]
        public ulong? IsCore{ get; set; }

        /// <summary>
        /// Risk service exposure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskExposure")]
        public long? RiskExposure{ get; set; }

        /// <summary>
        /// New Asset or Not. 1: New
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAsset")]
        public ulong? IsNewAsset{ get; set; }

        /// <summary>
        /// Gateway Status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// TSE's Actual Gateway Region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineRegion")]
        public string EngineRegion{ get; set; }

        /// <summary>
        /// Weak password risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeakPasswordRisk")]
        public ulong? WeakPasswordRisk{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamSimple(map, prefix + "OutboundPeakBandwidth", this.OutboundPeakBandwidth);
            this.SetParamSimple(map, prefix + "InboundPeakBandwidth", this.InboundPeakBandwidth);
            this.SetParamSimple(map, prefix + "OutboundCumulativeFlow", this.OutboundCumulativeFlow);
            this.SetParamSimple(map, prefix + "InboundCumulativeFlow", this.InboundCumulativeFlow);
            this.SetParamSimple(map, prefix + "NetworkAttack", this.NetworkAttack);
            this.SetParamSimple(map, prefix + "ExposedPort", this.ExposedPort);
            this.SetParamSimple(map, prefix + "ExposedVUL", this.ExposedVUL);
            this.SetParamSimple(map, prefix + "ConfigureRisk", this.ConfigureRisk);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ScanTask", this.ScanTask);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "AddressIPV6", this.AddressIPV6);
            this.SetParamSimple(map, prefix + "IsCore", this.IsCore);
            this.SetParamSimple(map, prefix + "RiskExposure", this.RiskExposure);
            this.SetParamSimple(map, prefix + "IsNewAsset", this.IsNewAsset);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "EngineRegion", this.EngineRegion);
            this.SetParamSimple(map, prefix + "WeakPasswordRisk", this.WeakPasswordRisk);
        }
    }
}

