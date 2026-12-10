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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class ModifyVirusAutoIsolateSettingRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Automatic isolation switch. Valid values: `true` (on); `false` (off).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoIsolateSwitch")]
        public bool? AutoIsolateSwitch{ get; set; }

        /// <summary>
        /// Whether to interrupt the process associated with the isolated file. Valid values: `true` (yes); `false` (no).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsKillProgress")]
        public bool? IsKillProgress{ get; set; }

        /// <summary>
        /// Enabling status customized by the user.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAutoIsolateKillSwitch")]
        public bool? UserAutoIsolateKillSwitch{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoIsolateSwitch", this.AutoIsolateSwitch);
            this.SetParamSimple(map, prefix + "IsKillProgress", this.IsKillProgress);
            this.SetParamSimple(map, prefix + "UserAutoIsolateKillSwitch", this.UserAutoIsolateKillSwitch);
        }
    }
}

