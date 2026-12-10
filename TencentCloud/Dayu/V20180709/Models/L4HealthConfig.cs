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

namespace TencentCloud.Dayu.V20180709.Models
{
    using System.Collections.Generic;

    public class L4HealthConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Forwarding protocol. Valid values: [TCP, UDP]
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Forwarding port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualPort")]
        public ulong? VirtualPort{ get; set; }

        /// <summary>
        /// 1: enabled, 0: disabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// Response timeout period in seconds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOut")]
        public ulong? TimeOut{ get; set; }

        /// <summary>
        /// Detection interval in seconds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Interval")]
        public ulong? Interval{ get; set; }

        /// <summary>
        /// Unhealthy threshold in times.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KickNum")]
        public ulong? KickNum{ get; set; }

        /// <summary>
        /// Healthy threshold in times.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliveNum")]
        public ulong? AliveNum{ get; set; }

        /// <summary>
        /// Session persistence duration in seconds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeepTime")]
        public ulong? KeepTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "VirtualPort", this.VirtualPort);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "TimeOut", this.TimeOut);
            this.SetParamSimple(map, prefix + "Interval", this.Interval);
            this.SetParamSimple(map, prefix + "KickNum", this.KickNum);
            this.SetParamSimple(map, prefix + "AliveNum", this.AliveNum);
            this.SetParamSimple(map, prefix + "KeepTime", this.KeepTime);
        }
    }
}

