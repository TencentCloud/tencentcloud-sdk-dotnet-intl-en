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

    public class CdbSellConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Memory size in MB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// CPU core count
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// Minimum disk size in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMin")]
        public long? VolumeMin{ get; set; }

        /// <summary>
        /// Maximum disk size in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMax")]
        public long? VolumeMax{ get; set; }

        /// <summary>
        /// Disk capacity increment in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeStep")]
        public long? VolumeStep{ get; set; }

        /// <summary>
        /// IO operations per second
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Iops")]
        public long? Iops{ get; set; }

        /// <summary>
        /// Application scenario description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Info")]
        public string Info{ get; set; }

        /// <summary>
        /// Status. The value `0` indicates that this specification is available.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Instance type, possible value ranges from UNIVERSAL (universal type), EXCLUSIVE (exclusive), BASIC (basic), to BASIC_V2 (basic v2).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// Engine type description. Valid values: `Innodb`, `RocksDB`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string EngineType{ get; set; }

        /// <summary>
        /// Purchasable specifications ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "VolumeMin", this.VolumeMin);
            this.SetParamSimple(map, prefix + "VolumeMax", this.VolumeMax);
            this.SetParamSimple(map, prefix + "VolumeStep", this.VolumeStep);
            this.SetParamSimple(map, prefix + "Iops", this.Iops);
            this.SetParamSimple(map, prefix + "Info", this.Info);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "EngineType", this.EngineType);
            this.SetParamSimple(map, prefix + "Id", this.Id);
        }
    }
}

