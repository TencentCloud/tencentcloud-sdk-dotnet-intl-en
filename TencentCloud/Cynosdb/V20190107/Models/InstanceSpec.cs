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

    public class InstanceSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance CPU. Measurement unit: core
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public ulong? Cpu{ get; set; }

        /// <summary>
        /// Instance memory. Unit: GB.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public ulong? Memory{ get; set; }

        /// <summary>
        /// Maximum available storage of an instance, unit: GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxStorageSize")]
        public ulong? MaxStorageSize{ get; set; }

        /// <summary>
        /// Minimum available storage of an instance, unit: GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinStorageSize")]
        public ulong? MinStorageSize{ get; set; }

        /// <summary>
        /// Whether there is inventory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasStock")]
        public bool? HasStock{ get; set; }

        /// <summary>
        /// Machine type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineType")]
        public string MachineType{ get; set; }

        /// <summary>
        /// Maximum IOPS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxIops")]
        public long? MaxIops{ get; set; }

        /// <summary>
        /// Maximum IO bandwidth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxIoBandWidth")]
        public long? MaxIoBandWidth{ get; set; }

        /// <summary>
        /// Regional inventory information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneStockInfos")]
        public ZoneStockInfo[] ZoneStockInfos{ get; set; }

        /// <summary>
        /// Inventory quantity
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StockCount")]
        public long? StockCount{ get; set; }

        /// <summary>
        /// Maximum cpu
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxCpu")]
        public float? MaxCpu{ get; set; }

        /// <summary>
        /// Minimum cpu
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinCpu")]
        public float? MinCpu{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "MaxStorageSize", this.MaxStorageSize);
            this.SetParamSimple(map, prefix + "MinStorageSize", this.MinStorageSize);
            this.SetParamSimple(map, prefix + "HasStock", this.HasStock);
            this.SetParamSimple(map, prefix + "MachineType", this.MachineType);
            this.SetParamSimple(map, prefix + "MaxIops", this.MaxIops);
            this.SetParamSimple(map, prefix + "MaxIoBandWidth", this.MaxIoBandWidth);
            this.SetParamArrayObj(map, prefix + "ZoneStockInfos.", this.ZoneStockInfos);
            this.SetParamSimple(map, prefix + "StockCount", this.StockCount);
            this.SetParamSimple(map, prefix + "MaxCpu", this.MaxCpu);
            this.SetParamSimple(map, prefix + "MinCpu", this.MinCpu);
        }
    }
}

