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

    public class TransferClusterZoneRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Source cluster Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Target zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstZone")]
        public string DstZone{ get; set; }

        /// <summary>
        /// Threshold for primary-secondary data latency verification during cross-AZ migration, in milliseconds (ms).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxLag")]
        public long? MaxLag{ get; set; }

        /// <summary>
        /// Immediate: immediate execution. InMaintain: execute within the time window.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransferType")]
        public string TransferType{ get; set; }

        /// <summary>
        /// Secondary AZ in a multi-availability zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstSlaveZone")]
        public string DstSlaveZone{ get; set; }

        /// <summary>
        /// Target zone info for proxy migration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyZones")]
        public ProxyZone[] ProxyZones{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "DstZone", this.DstZone);
            this.SetParamSimple(map, prefix + "MaxLag", this.MaxLag);
            this.SetParamSimple(map, prefix + "TransferType", this.TransferType);
            this.SetParamSimple(map, prefix + "DstSlaveZone", this.DstSlaveZone);
            this.SetParamArrayObj(map, prefix + "ProxyZones.", this.ProxyZones);
        }
    }
}

