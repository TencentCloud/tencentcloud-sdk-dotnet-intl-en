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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class AssetMachineDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Server QUUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Quuid")]
        public string Quuid{ get; set; }

        /// <summary>
        /// Server UUID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// Private IP address of server
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineIp")]
        public string MachineIp{ get; set; }

        /// <summary>
        /// Server name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineName")]
        public string MachineName{ get; set; }

        /// <summary>
        /// Operating system name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsInfo")]
        public string OsInfo{ get; set; }

        /// <summary>
        /// CPU information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public string Cpu{ get; set; }

        /// <summary>
        /// Memory capacity, in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemSize")]
        public ulong? MemSize{ get; set; }

        /// <summary>
        /// Memory utilization, in percentage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemLoad")]
        public string MemLoad{ get; set; }

        /// <summary>
        /// Hard disk capacity, in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public ulong? DiskSize{ get; set; }

        /// <summary>
        /// Hard disk usage, in percentage
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskLoad")]
        public string DiskLoad{ get; set; }

        /// <summary>
        /// Number of partitions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCount")]
        public ulong? PartitionCount{ get; set; }

        /// <summary>
        /// Host public IP address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineWanIp")]
        public string MachineWanIp{ get; set; }

        /// <summary>
        /// Number of CPU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuSize")]
        public ulong? CpuSize{ get; set; }

        /// <summary>
        /// CPU load
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuLoad")]
        public string CpuLoad{ get; set; }

        /// <summary>
        /// Protection level: 0 Basic version, 1 Pro edition, 2 Flagship edition, 3 Lightweight edition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectLevel")]
        public ulong? ProtectLevel{ get; set; }

        /// <summary>
        /// Risk status: UNKNOW - unknown; RISK - risky; SAFT - Safe
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskStatus")]
        public string RiskStatus{ get; set; }

        /// <summary>
        /// Days protected
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtectDays")]
        public ulong? ProtectDays{ get; set; }

        /// <summary>
        /// Professional edition activation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuyTime")]
        public string BuyTime{ get; set; }

        /// <summary>
        /// Professional edition expiration time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Kernel version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoreVersion")]
        public string CoreVersion{ get; set; }

        /// <summary>
        /// Linux/Windows
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsType")]
        public string OsType{ get; set; }

        /// <summary>
        /// Agent version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentVersion")]
        public string AgentVersion{ get; set; }

        /// <summary>
        /// Installation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstallTime")]
        public string InstallTime{ get; set; }

        /// <summary>
        /// System startup time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BootTime")]
        public string BootTime{ get; set; }

        /// <summary>
        /// Last online time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastLiveTime")]
        public string LastLiveTime{ get; set; }

        /// <summary>
        /// Manufacturer
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Producer")]
        public string Producer{ get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SerialNumber")]
        public string SerialNumber{ get; set; }

        /// <summary>
        /// Network interface
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetCards")]
        public AssetNetworkCardInfo[] NetCards{ get; set; }

        /// <summary>
        /// Partition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disks")]
        public AssetDiskPartitionInfo[] Disks{ get; set; }

        /// <summary>
        /// 0: online; 1: offline
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Business group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public ulong? ProjectId{ get; set; }

        /// <summary>
        /// Server model
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceVersion")]
        public string DeviceVersion{ get; set; }

        /// <summary>
        /// Offline time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineTime")]
        public string OfflineTime{ get; set; }

        /// <summary>
        /// Host ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Data update time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// Host Additional Information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineExtraInfo")]
        public MachineExtraInfo MachineExtraInfo{ get; set; }

        /// <summary>
        /// CpuLoadVul
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuLoadVul")]
        public string CpuLoadVul{ get; set; }

        /// <summary>
        /// Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public string FirstTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Quuid", this.Quuid);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "MachineIp", this.MachineIp);
            this.SetParamSimple(map, prefix + "MachineName", this.MachineName);
            this.SetParamSimple(map, prefix + "OsInfo", this.OsInfo);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "MemSize", this.MemSize);
            this.SetParamSimple(map, prefix + "MemLoad", this.MemLoad);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "DiskLoad", this.DiskLoad);
            this.SetParamSimple(map, prefix + "PartitionCount", this.PartitionCount);
            this.SetParamSimple(map, prefix + "MachineWanIp", this.MachineWanIp);
            this.SetParamSimple(map, prefix + "CpuSize", this.CpuSize);
            this.SetParamSimple(map, prefix + "CpuLoad", this.CpuLoad);
            this.SetParamSimple(map, prefix + "ProtectLevel", this.ProtectLevel);
            this.SetParamSimple(map, prefix + "RiskStatus", this.RiskStatus);
            this.SetParamSimple(map, prefix + "ProtectDays", this.ProtectDays);
            this.SetParamSimple(map, prefix + "BuyTime", this.BuyTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CoreVersion", this.CoreVersion);
            this.SetParamSimple(map, prefix + "OsType", this.OsType);
            this.SetParamSimple(map, prefix + "AgentVersion", this.AgentVersion);
            this.SetParamSimple(map, prefix + "InstallTime", this.InstallTime);
            this.SetParamSimple(map, prefix + "BootTime", this.BootTime);
            this.SetParamSimple(map, prefix + "LastLiveTime", this.LastLiveTime);
            this.SetParamSimple(map, prefix + "Producer", this.Producer);
            this.SetParamSimple(map, prefix + "SerialNumber", this.SerialNumber);
            this.SetParamArrayObj(map, prefix + "NetCards.", this.NetCards);
            this.SetParamArrayObj(map, prefix + "Disks.", this.Disks);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "DeviceVersion", this.DeviceVersion);
            this.SetParamSimple(map, prefix + "OfflineTime", this.OfflineTime);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamObj(map, prefix + "MachineExtraInfo.", this.MachineExtraInfo);
            this.SetParamSimple(map, prefix + "CpuLoadVul", this.CpuLoadVul);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
        }
    }
}

