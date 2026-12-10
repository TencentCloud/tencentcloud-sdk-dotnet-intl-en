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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class InstanceNode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Primary key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Node Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeId")]
        public string NodeId{ get; set; }

        /// <summary>
        /// Instance Ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// Instance EniIp
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EniIp")]
        public string EniIp{ get; set; }

        /// <summary>
        /// Instance Port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// Instance SpecCode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecCode")]
        public string SpecCode{ get; set; }

        /// <summary>
        /// Instance NodeName
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// Instance Cpu
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// Instance memory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mem")]
        public long? Mem{ get; set; }

        /// <summary>
        /// Instance Disk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disk")]
        public long? Disk{ get; set; }

        /// <summary>
        /// Instance type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Instance status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Instance version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// Instance region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Instance LocalDNS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalDNS")]
        public string LocalDNS{ get; set; }

        /// <summary>
        /// Instance Region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Instance log disk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDisk")]
        public long? LogDisk{ get; set; }

        /// <summary>
        /// Instance data disk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisk")]
        public long? DataDisk{ get; set; }

        /// <summary>
        /// Instance Zone ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneID")]
        public string ZoneID{ get; set; }

        /// <summary>
        /// Instance SpecName
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecName")]
        public string SpecName{ get; set; }

        /// <summary>
        /// Instance Replicas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// Instance Shards
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shards")]
        public long? Shards{ get; set; }

        /// <summary>
        /// Instance data replica
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataReplicas")]
        public long? DataReplicas{ get; set; }

        /// <summary>
        /// Instance initialization parameter
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Params")]
        public string Params{ get; set; }

        /// <summary>
        /// Storage medium, CLOUD_PREMIUM: Premium Cloud Disk, CLOUD_SSD: SSD cloud disk, CLOUD_HSSD: HSSD cloud disk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "NodeId", this.NodeId);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "EniIp", this.EniIp);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "SpecCode", this.SpecCode);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Mem", this.Mem);
            this.SetParamSimple(map, prefix + "Disk", this.Disk);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "LocalDNS", this.LocalDNS);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "LogDisk", this.LogDisk);
            this.SetParamSimple(map, prefix + "DataDisk", this.DataDisk);
            this.SetParamSimple(map, prefix + "ZoneID", this.ZoneID);
            this.SetParamSimple(map, prefix + "SpecName", this.SpecName);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamSimple(map, prefix + "Shards", this.Shards);
            this.SetParamSimple(map, prefix + "DataReplicas", this.DataReplicas);
            this.SetParamSimple(map, prefix + "Params", this.Params);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
        }
    }
}

