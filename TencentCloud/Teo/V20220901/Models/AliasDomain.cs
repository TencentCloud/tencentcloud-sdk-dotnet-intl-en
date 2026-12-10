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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class AliasDomain : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Alias domain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasName")]
        public string AliasName{ get; set; }

        /// <summary>
        /// Zone ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// Target domain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetName")]
        public string TargetName{ get; set; }

        /// <summary>
        /// Status of the alias domain name. Valid values:
        /// <li> active: effective; </li>
        /// <li> pending: deploying.</li>
        /// <li> conflict: Retrieved. </li>
        /// <li> stop: deactivated;</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Blocking mode. Valid values:
        /// <li>`0`: not blocked;</li>
        /// <li> 11: Block due to regulatory compliance;</li>
        /// <li> 14: Banned for non-filing.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForbidMode")]
        public long? ForbidMode{ get; set; }

        /// <summary>
        /// Alias domain creation time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public string CreatedOn{ get; set; }

        /// <summary>
        /// Alias domain name modification time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedOn")]
        public string ModifiedOn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AliasName", this.AliasName);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "TargetName", this.TargetName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ForbidMode", this.ForbidMode);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "ModifiedOn", this.ModifiedOn);
        }
    }
}

