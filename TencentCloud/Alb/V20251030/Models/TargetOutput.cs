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

namespace TencentCloud.Alb.V20251030.Models
{
    using System.Collections.Generic;

    public class TargetOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Network-interface ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EniId")]
        public string EniId{ get; set; }

        /// <summary>
        /// Port used by the real server. Value range: **1-65535**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// Backend service instance ID. For a CVM instance, the format is "ins-" followed by 8 alphanumeric characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetId")]
        public string TargetId{ get; set; }

        /// <summary>
        /// Backend service IP. At least one of **TargetIp** and **TargetId** is required.
        /// 
        /// - When the server group is of the **Instance** type, this parameter is the primary or secondary private IP of **Eni**.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetIp")]
        public string TargetIp{ get; set; }

        /// <summary>
        /// Backend service name. Currently, only CVM backend services return a valid name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetName")]
        public string TargetName{ get; set; }

        /// <summary>
        /// Backend service status. Valid values:
        /// - **Adding**: Adding.
        /// - **Active**: available status.
        /// - **Configuring**: configuration in progress.
        /// - **Removing**: removing.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetStatus")]
        public string TargetStatus{ get; set; }

        /// <summary>
        /// Backend service type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetType")]
        public string TargetType{ get; set; }

        /// <summary>
        /// Weight of the backend service. Value range: **0-100**. Default value: **100**. If the weight is set to **0**, no request will be forwarded to this backend service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public ulong? Weight{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EniId", this.EniId);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "TargetId", this.TargetId);
            this.SetParamSimple(map, prefix + "TargetIp", this.TargetIp);
            this.SetParamSimple(map, prefix + "TargetName", this.TargetName);
            this.SetParamSimple(map, prefix + "TargetStatus", this.TargetStatus);
            this.SetParamSimple(map, prefix + "TargetType", this.TargetType);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
        }
    }
}

