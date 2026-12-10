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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class RegionInstanceSpecInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Number of CPU cores
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// Memory size.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// Minimum storage size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinStorageSize")]
        public long? MinStorageSize{ get; set; }

        /// <summary>
        /// Maximum storage size
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStorageSize")]
        public long? MaxStorageSize{ get; set; }

        /// <summary>
        /// Whether there is inventory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasStock")]
        public bool? HasStock{ get; set; }

        /// <summary>
        /// Instance type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Storage type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// Minimum replica count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinReplicaNum")]
        public ulong? MinReplicaNum{ get; set; }

        /// <summary>
        /// Maximum number of replicas
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReplicaNum")]
        public ulong? MaxReplicaNum{ get; set; }

        /// <summary>
        /// Availability zone inventory information list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneStockInfos")]
        public ZoneStockInfo4Libra[] ZoneStockInfos{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "MinStorageSize", this.MinStorageSize);
            this.SetParamSimple(map, prefix + "MaxStorageSize", this.MaxStorageSize);
            this.SetParamSimple(map, prefix + "HasStock", this.HasStock);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "MinReplicaNum", this.MinReplicaNum);
            this.SetParamSimple(map, prefix + "MaxReplicaNum", this.MaxReplicaNum);
            this.SetParamArrayObj(map, prefix + "ZoneStockInfos.", this.ZoneStockInfos);
        }
    }
}

