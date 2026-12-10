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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class LogicBackupConfigInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether automatic logical backup is enabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicBackupEnable")]
        public string LogicBackupEnable{ get; set; }

        /// <summary>
        /// <p>Start time of automatic logical backup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicBackupTimeBeg")]
        public ulong? LogicBackupTimeBeg{ get; set; }

        /// <summary>
        /// <p>Auto logic backup end time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicBackupTimeEnd")]
        public ulong? LogicBackupTimeEnd{ get; set; }

        /// <summary>
        /// <p>Automated logic backup retention time<br>Unit: seconds</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicReserveDuration")]
        public ulong? LogicReserveDuration{ get; set; }

        /// <summary>
        /// <p>Whether cross-regional logical backup is enabled<br>Available values: ON/OFF</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicCrossRegionsEnable")]
        public string LogicCrossRegionsEnable{ get; set; }

        /// <summary>
        /// <p>Cross-regional logical backup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicCrossRegions")]
        public string[] LogicCrossRegions{ get; set; }

        /// <summary>
        /// <p>Backup delivery relationship</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCopyVaults")]
        public CreateBackupVaultItem[] AutoCopyVaults{ get; set; }

        /// <summary>
        /// <p>Day</p><p>Unit: cross-regional logical backup retention time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicCrossRegionSaveDays")]
        public long? LogicCrossRegionSaveDays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LogicBackupEnable", this.LogicBackupEnable);
            this.SetParamSimple(map, prefix + "LogicBackupTimeBeg", this.LogicBackupTimeBeg);
            this.SetParamSimple(map, prefix + "LogicBackupTimeEnd", this.LogicBackupTimeEnd);
            this.SetParamSimple(map, prefix + "LogicReserveDuration", this.LogicReserveDuration);
            this.SetParamSimple(map, prefix + "LogicCrossRegionsEnable", this.LogicCrossRegionsEnable);
            this.SetParamArraySimple(map, prefix + "LogicCrossRegions.", this.LogicCrossRegions);
            this.SetParamArrayObj(map, prefix + "AutoCopyVaults.", this.AutoCopyVaults);
            this.SetParamSimple(map, prefix + "LogicCrossRegionSaveDays", this.LogicCrossRegionSaveDays);
        }
    }
}

