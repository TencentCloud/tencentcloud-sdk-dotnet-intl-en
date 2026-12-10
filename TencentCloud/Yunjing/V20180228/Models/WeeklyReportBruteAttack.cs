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

namespace TencentCloud.Yunjing.V20180228.Models
{
    using System.Collections.Generic;

    public class WeeklyReportBruteAttack : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Server IP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MachineIp")]
        public string MachineIp{ get; set; }

        /// <summary>
        /// Hacked username.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// Source IP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcIp")]
        public string SrcIp{ get; set; }

        /// <summary>
        /// Number of attempts.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public ulong? Count{ get; set; }

        /// <summary>
        /// Attack time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackTime")]
        public string AttackTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MachineIp", this.MachineIp);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "SrcIp", this.SrcIp);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "AttackTime", this.AttackTime);
        }
    }
}

