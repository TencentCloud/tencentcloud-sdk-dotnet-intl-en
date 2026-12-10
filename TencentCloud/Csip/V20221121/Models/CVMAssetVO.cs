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

    public class CVMAssetVO : TencentCloud.Common.AbstractModel
    {
        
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
        /// Region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Protection status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CWPStatus")]
        public ulong? CWPStatus{ get; set; }

        /// <summary>
        /// Asset creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCreateTime")]
        public string AssetCreateTime{ get; set; }

        /// <summary>
        /// Public IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// Private IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// vpc id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// VPC Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// App ID information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// User UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Nickname.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// Availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableArea")]
        public string AvailableArea{ get; set; }

        /// <summary>
        /// Core or Not
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCore")]
        public ulong? IsCore{ get; set; }

        /// <summary>
        /// Subnet ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// Subnet Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// Host security Agent UUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceUuid")]
        public string InstanceUuid{ get; set; }

        /// <summary>
        /// CVM UUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceQUuid")]
        public string InstanceQUuid{ get; set; }

        /// <summary>
        /// OS Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsName")]
        public string OsName{ get; set; }

        /// <summary>
        /// Partition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCount")]
        public ulong? PartitionCount{ get; set; }

        /// <summary>
        /// CPU Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPUInfo")]
        public string CPUInfo{ get; set; }

        /// <summary>
        /// CPU Size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPUSize")]
        public ulong? CPUSize{ get; set; }

        /// <summary>
        /// CPU Load
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CPULoad")]
        public string CPULoad{ get; set; }

        /// <summary>
        /// Memory size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemorySize")]
        public string MemorySize{ get; set; }

        /// <summary>
        /// Memory Load
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryLoad")]
        public string MemoryLoad{ get; set; }

        /// <summary>
        /// Hard disk size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public string DiskSize{ get; set; }

        /// <summary>
        /// Hard Disk Load
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskLoad")]
        public string DiskLoad{ get; set; }

        /// <summary>
        /// Number of Accounts
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountCount")]
        public string AccountCount{ get; set; }

        /// <summary>
        /// Number of Processes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessCount")]
        public string ProcessCount{ get; set; }

        /// <summary>
        /// Software application
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppCount")]
        public string AppCount{ get; set; }

        /// <summary>
        /// Listening port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortCount")]
        public ulong? PortCount{ get; set; }

        /// <summary>
        /// Network attack
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attack")]
        public ulong? Attack{ get; set; }

        /// <summary>
        /// Network access
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Access")]
        public ulong? Access{ get; set; }

        /// <summary>
        /// Network Interception
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Intercept")]
        public ulong? Intercept{ get; set; }

        /// <summary>
        /// Inbound peak bandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InBandwidth")]
        public string InBandwidth{ get; set; }

        /// <summary>
        /// Outbound peak bandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutBandwidth")]
        public string OutBandwidth{ get; set; }

        /// <summary>
        /// Total inbound traffic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InFlow")]
        public string InFlow{ get; set; }

        /// <summary>
        /// Outbound cumulative traffic
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutFlow")]
        public string OutFlow{ get; set; }

        /// <summary>
        /// Last scan time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }

        /// <summary>
        /// Malicious outgoing request
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetWorkOut")]
        public ulong? NetWorkOut{ get; set; }

        /// <summary>
        /// Port risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortRisk")]
        public ulong? PortRisk{ get; set; }

        /// <summary>
        /// Vulnerability risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulnerabilityRisk")]
        public ulong? VulnerabilityRisk{ get; set; }

        /// <summary>
        /// Configuration risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigurationRisk")]
        public ulong? ConfigurationRisk{ get; set; }

        /// <summary>
        /// Scan Task Count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTask")]
        public ulong? ScanTask{ get; set; }

        /// <summary>
        /// Tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public Tag[] Tag{ get; set; }

        /// <summary>
        /// memberId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string MemberId{ get; set; }

        /// <summary>
        /// Full OS Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Os")]
        public string Os{ get; set; }

        /// <summary>
        /// Risk service exposure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskExposure")]
        public long? RiskExposure{ get; set; }

        /// <summary>
        /// Simulated Attack Tool Status. 0 indicates not installed. 1 indicates installed. 2 indicates offline.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BASAgentStatus")]
        public long? BASAgentStatus{ get; set; }

        /// <summary>
        /// 1-New Asset; 0-Not a New Asset
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNewAsset")]
        public ulong? IsNewAsset{ get; set; }

        /// <summary>
        /// 0: not installed; 1: installed; 2: installing
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVMAgentStatus")]
        public long? CVMAgentStatus{ get; set; }

        /// <summary>
        /// 1: Enable; 0: Not enabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVMStatus")]
        public long? CVMStatus{ get; set; }

        /// <summary>
        /// 1: Installed on the client 0: Not installed 2: Agentless
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefenseModel")]
        public long? DefenseModel{ get; set; }

        /// <summary>
        /// 1: installed; 0: not installed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TatStatus")]
        public long? TatStatus{ get; set; }

        /// <summary>
        /// cpu trend chart
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuTrend")]
        public Element[] CpuTrend{ get; set; }

        /// <summary>
        /// Memory trend chart
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryTrend")]
        public Element[] MemoryTrend{ get; set; }

        /// <summary>
        /// 1: agent online 0: agent offline 2: Host offline
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentStatus")]
        public long? AgentStatus{ get; set; }

        /// <summary>
        /// Number of protection shutdowns this month
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloseDefenseCount")]
        public long? CloseDefenseCount{ get; set; }

        /// <summary>
        /// Running status.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceState")]
        public string InstanceState{ get; set; }

        /// <summary>
        /// Security group data
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// Physical memory usage in KB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemRss")]
        public long? AgentMemRss{ get; set; }

        /// <summary>
        /// CPU utilization percentage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuPer")]
        public float? AgentCpuPer{ get; set; }

        /// <summary>
        /// appid that the cvm actually belongs to
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealAppid")]
        public long? RealAppid{ get; set; }

        /// <summary>
        /// Cloud asset type: 0: Tencent Cloud, 1: aws, 2: azure
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }

        /// <summary>
        /// Host Protection Status Enumeration
        /// 0: not installed
        /// 1: In basic edition protection
        /// 2: In inclusive edition protection
        /// 3: Protection by pro edition
        /// 4: Flagship edition protection
        /// 5: offline
        /// 6: Shutdown
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectStatus")]
        public long? ProtectStatus{ get; set; }

        /// <summary>
        /// Last offline time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineTime")]
        public string OfflineTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "CWPStatus", this.CWPStatus);
            this.SetParamSimple(map, prefix + "AssetCreateTime", this.AssetCreateTime);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "AvailableArea", this.AvailableArea);
            this.SetParamSimple(map, prefix + "IsCore", this.IsCore);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "InstanceUuid", this.InstanceUuid);
            this.SetParamSimple(map, prefix + "InstanceQUuid", this.InstanceQUuid);
            this.SetParamSimple(map, prefix + "OsName", this.OsName);
            this.SetParamSimple(map, prefix + "PartitionCount", this.PartitionCount);
            this.SetParamSimple(map, prefix + "CPUInfo", this.CPUInfo);
            this.SetParamSimple(map, prefix + "CPUSize", this.CPUSize);
            this.SetParamSimple(map, prefix + "CPULoad", this.CPULoad);
            this.SetParamSimple(map, prefix + "MemorySize", this.MemorySize);
            this.SetParamSimple(map, prefix + "MemoryLoad", this.MemoryLoad);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "DiskLoad", this.DiskLoad);
            this.SetParamSimple(map, prefix + "AccountCount", this.AccountCount);
            this.SetParamSimple(map, prefix + "ProcessCount", this.ProcessCount);
            this.SetParamSimple(map, prefix + "AppCount", this.AppCount);
            this.SetParamSimple(map, prefix + "PortCount", this.PortCount);
            this.SetParamSimple(map, prefix + "Attack", this.Attack);
            this.SetParamSimple(map, prefix + "Access", this.Access);
            this.SetParamSimple(map, prefix + "Intercept", this.Intercept);
            this.SetParamSimple(map, prefix + "InBandwidth", this.InBandwidth);
            this.SetParamSimple(map, prefix + "OutBandwidth", this.OutBandwidth);
            this.SetParamSimple(map, prefix + "InFlow", this.InFlow);
            this.SetParamSimple(map, prefix + "OutFlow", this.OutFlow);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "NetWorkOut", this.NetWorkOut);
            this.SetParamSimple(map, prefix + "PortRisk", this.PortRisk);
            this.SetParamSimple(map, prefix + "VulnerabilityRisk", this.VulnerabilityRisk);
            this.SetParamSimple(map, prefix + "ConfigurationRisk", this.ConfigurationRisk);
            this.SetParamSimple(map, prefix + "ScanTask", this.ScanTask);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamSimple(map, prefix + "MemberId", this.MemberId);
            this.SetParamSimple(map, prefix + "Os", this.Os);
            this.SetParamSimple(map, prefix + "RiskExposure", this.RiskExposure);
            this.SetParamSimple(map, prefix + "BASAgentStatus", this.BASAgentStatus);
            this.SetParamSimple(map, prefix + "IsNewAsset", this.IsNewAsset);
            this.SetParamSimple(map, prefix + "CVMAgentStatus", this.CVMAgentStatus);
            this.SetParamSimple(map, prefix + "CVMStatus", this.CVMStatus);
            this.SetParamSimple(map, prefix + "DefenseModel", this.DefenseModel);
            this.SetParamSimple(map, prefix + "TatStatus", this.TatStatus);
            this.SetParamArrayObj(map, prefix + "CpuTrend.", this.CpuTrend);
            this.SetParamArrayObj(map, prefix + "MemoryTrend.", this.MemoryTrend);
            this.SetParamSimple(map, prefix + "AgentStatus", this.AgentStatus);
            this.SetParamSimple(map, prefix + "CloseDefenseCount", this.CloseDefenseCount);
            this.SetParamSimple(map, prefix + "InstanceState", this.InstanceState);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "AgentMemRss", this.AgentMemRss);
            this.SetParamSimple(map, prefix + "AgentCpuPer", this.AgentCpuPer);
            this.SetParamSimple(map, prefix + "RealAppid", this.RealAppid);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "ProtectStatus", this.ProtectStatus);
            this.SetParamSimple(map, prefix + "OfflineTime", this.OfflineTime);
        }
    }
}

