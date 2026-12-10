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

    public class AssetCluster : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tenant ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// Tenant uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Tenant Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }

        /// <summary>
        /// Cluster name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// Cluster type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// Cluster Creation Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceCreateTime")]
        public string InstanceCreateTime{ get; set; }

        /// <summary>
        /// Status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Cluster protection status. Enumerations on the left and displays on the right.
        /// Cluster protection status 
        /// 0: Not connected
        /// 1: No protection 
        /// 2: Partial protection 
        /// 3: Under protection 
        /// 4: Access exception 
        /// 5: Accessing 
        /// 6: Uninstalling 
        /// 7: Uninstallation exception
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectStatus")]
        public long? ProtectStatus{ get; set; }

        /// <summary>
        /// Access information. Being not empty indicates an access exception message.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectInfo")]
        public string ProtectInfo{ get; set; }

        /// <summary>
        /// VPC id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// VPC name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// kubernetes version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KubernetesVersion")]
        public string KubernetesVersion{ get; set; }

        /// <summary>
        /// Runtime component
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Component")]
        public string Component{ get; set; }

        /// <summary>
        /// Runtime component version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentVersion")]
        public string ComponentVersion{ get; set; }

        /// <summary>
        /// Component status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentStatus")]
        public string ComponentStatus{ get; set; }

        /// <summary>
        /// Health Checkup Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTime")]
        public string CheckTime{ get; set; }

        /// <summary>
        /// Number of associated hosts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineCount")]
        public long? MachineCount{ get; set; }

        /// <summary>
        /// Associated Pod Count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodCount")]
        public long? PodCount{ get; set; }

        /// <summary>
        /// Associated Service Count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceCount")]
        public long? ServiceCount{ get; set; }

        /// <summary>
        /// Vulnerability risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulRisk")]
        public long? VulRisk{ get; set; }

        /// <summary>
        /// Configuration risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CFGRisk")]
        public long? CFGRisk{ get; set; }

        /// <summary>
        /// Health Checkup Count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckCount")]
        public long? CheckCount{ get; set; }

        /// <summary>
        /// Whether it is core. 1: Core; 2: Non-core.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCore")]
        public long? IsCore{ get; set; }

        /// <summary>
        /// New Asset or Not. 1: New
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAsset")]
        public ulong? IsNewAsset{ get; set; }

        /// <summary>
        /// Cloud asset type: 0: Tencent Cloud, 1: aws, 2: azure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "InstanceCreateTime", this.InstanceCreateTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ProtectStatus", this.ProtectStatus);
            this.SetParamSimple(map, prefix + "ProtectInfo", this.ProtectInfo);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "KubernetesVersion", this.KubernetesVersion);
            this.SetParamSimple(map, prefix + "Component", this.Component);
            this.SetParamSimple(map, prefix + "ComponentVersion", this.ComponentVersion);
            this.SetParamSimple(map, prefix + "ComponentStatus", this.ComponentStatus);
            this.SetParamSimple(map, prefix + "CheckTime", this.CheckTime);
            this.SetParamSimple(map, prefix + "MachineCount", this.MachineCount);
            this.SetParamSimple(map, prefix + "PodCount", this.PodCount);
            this.SetParamSimple(map, prefix + "ServiceCount", this.ServiceCount);
            this.SetParamSimple(map, prefix + "VulRisk", this.VulRisk);
            this.SetParamSimple(map, prefix + "CFGRisk", this.CFGRisk);
            this.SetParamSimple(map, prefix + "CheckCount", this.CheckCount);
            this.SetParamSimple(map, prefix + "IsCore", this.IsCore);
            this.SetParamSimple(map, prefix + "IsNewAsset", this.IsNewAsset);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

