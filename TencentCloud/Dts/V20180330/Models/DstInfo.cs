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

namespace TencentCloud.Dts.V20180330.Models
{
    using System.Collections.Generic;

    public class DstInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Target instance region, such as ap-guangzhou
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Target instance ID, such as cdb-jd92ijd8
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Target instance VIP, which has been disused and does not need to be entered
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        [System.Obsolete]
        public string Ip{ get; set; }

        /// <summary>
        /// Target instance Vport, which has been disused and does not need to be entered
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        [System.Obsolete]
        public long? Port{ get; set; }

        /// <summary>
        /// Only valid for MySQL currently. For instance-level migration, the value range is: 1 (read-only), 0 (read/write)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadOnly")]
        public long? ReadOnly{ get; set; }

        /// <summary>
        /// Target database account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// Target database password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "ReadOnly", this.ReadOnly);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "Password", this.Password);
        }
    }
}

