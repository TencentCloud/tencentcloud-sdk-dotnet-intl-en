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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CICDToken : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>CI/CD name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Token for integration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Token")]
        public string Token{ get; set; }

        /// <summary>
        /// <p>Result storage duration of scan</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// <p>Scanned file.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileCnt")]
        public ulong? FileCnt{ get; set; }

        /// <summary>
        /// <p>Latest scan status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanStatus")]
        public string LastScanStatus{ get; set; }

        /// <summary>
        /// <p>Last scan time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Token", this.Token);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "FileCnt", this.FileCnt);
            this.SetParamSimple(map, prefix + "LastScanStatus", this.LastScanStatus);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
        }
    }
}

