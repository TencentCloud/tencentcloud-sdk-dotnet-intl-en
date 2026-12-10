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

    public class Identification : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Site name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// Verify a subdomain. This value is empty when verifying a site. A subdomain is verified for a specific subdomain.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// Verification status. Valid values:
        /// <li>pending: verifying.</li>
        /// <li> finished: verification complete.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Site ownership verification: Dns verification information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ascription")]
        public AscriptionInfo Ascription{ get; set; }

        /// <summary>
        /// Current NS record of the domain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalNameServers")]
        public string[] OriginalNameServers{ get; set; }

        /// <summary>
        /// Site ownership verification: file verification information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileAscription")]
        public FileAscriptionInfo FileAscription{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamObj(map, prefix + "Ascription.", this.Ascription);
            this.SetParamArraySimple(map, prefix + "OriginalNameServers.", this.OriginalNameServers);
            this.SetParamObj(map, prefix + "FileAscription.", this.FileAscription);
        }
    }
}

