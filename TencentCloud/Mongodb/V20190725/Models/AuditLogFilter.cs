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

namespace TencentCloud.Mongodb.V20190725.Models
{
    using System.Collections.Generic;

    public class AuditLogFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Client IP address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string[] Host{ get; set; }

        /// <summary>
        /// Username.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string[] User{ get; set; }

        /// <summary>
        /// Execution time. Unit: ms. Filter audit logs with execution time more than this value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecTime")]
        public ulong? ExecTime{ get; set; }

        /// <summary>
        /// Number of affected rows. Filter audit logs with affected rows more than this value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectRows")]
        public ulong? AffectRows{ get; set; }

        /// <summary>
        /// Operation type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Atype")]
        public string[] Atype{ get; set; }

        /// <summary>
        /// Execution result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public string[] Result{ get; set; }

        /// <summary>
        /// Filter logs using this keyword
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Param")]
        public string[] Param{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Host.", this.Host);
            this.SetParamArraySimple(map, prefix + "User.", this.User);
            this.SetParamSimple(map, prefix + "ExecTime", this.ExecTime);
            this.SetParamSimple(map, prefix + "AffectRows", this.AffectRows);
            this.SetParamArraySimple(map, prefix + "Atype.", this.Atype);
            this.SetParamArraySimple(map, prefix + "Result.", this.Result);
            this.SetParamArraySimple(map, prefix + "Param.", this.Param);
        }
    }
}

