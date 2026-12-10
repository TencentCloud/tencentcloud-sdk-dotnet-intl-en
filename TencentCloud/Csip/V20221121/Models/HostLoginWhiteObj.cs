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

    public class HostLoginWhiteObj : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Add a region to the allowlist</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Places")]
        public Place[] Places{ get; set; }

        /// <summary>
        /// <p>Allowlisted source IP address. IP ranges are supported. Multiple IPs are separated by commas.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcIp")]
        public string SrcIp{ get; set; }

        /// <summary>
        /// <p>Allowlisted username separated by commas</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>Whether it is effective globally. 1: all hosts; 0: only a single host&#39;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGlobal")]
        public ulong? IsGlobal{ get; set; }

        /// <summary>
        /// <p>Machine information list with allowlist effective</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostInfos")]
        public HostInfo[] HostInfos{ get; set; }

        /// <summary>
        /// <p>Remarks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>Start time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>End time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Places.", this.Places);
            this.SetParamSimple(map, prefix + "SrcIp", this.SrcIp);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "IsGlobal", this.IsGlobal);
            this.SetParamArrayObj(map, prefix + "HostInfos.", this.HostInfos);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

