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

    public class BackupConfigInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>System automation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupCustomAutoTime")]
        public bool? BackupCustomAutoTime{ get; set; }

        /// <summary>
        /// <p>Refers to the full backup start time, [0-24*3600], for example, 0:00, 1:00, 2:00 are 0, 3600, 7200 respectively</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTimeBeg")]
        public ulong? BackupTimeBeg{ get; set; }

        /// <summary>
        /// <p>Indicates the full backup end time, [0-24*3600], for example, 0:00, 1:00, 2:00 are 0, 3600, 7200 respectively</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTimeEnd")]
        public ulong? BackupTimeEnd{ get; set; }

        /// <summary>
        /// <p>Currently this parameter cannot be modified and no need to specify. Backup frequency is an array of length 7, corresponding to the backup method from Sunday to Saturday, full-full backup, increment-incremental backup.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupWeekDays")]
        public string[] BackupWeekDays{ get; set; }

        /// <summary>
        /// <p>Interval</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupIntervalTime")]
        public long? BackupIntervalTime{ get; set; }

        /// <summary>
        /// <p>Indicates the backup retention period in seconds. Data will be cleaned up after this time. Seven days is represented as 3600*24*7=604800, with a maximum of 158112000.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReserveDuration")]
        public ulong? ReserveDuration{ get; set; }

        /// <summary>
        /// <p>Cross-region backup enabled<br>yes-enabled<br>no-disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionsEnable")]
        public string CrossRegionsEnable{ get; set; }

        /// <summary>
        /// <p>Cross-regional backup region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegions")]
        public string[] CrossRegions{ get; set; }

        /// <summary>
        /// <p>Cross-region backup retention period</p><p>Unit: day</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionSaveDays")]
        public long? CrossRegionSaveDays{ get; set; }

        /// <summary>
        /// <p>Automatic data backup trigger policy, periodically: automatic periodic backup, frequent: high frequency backup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupTriggerStrategy")]
        public string BackupTriggerStrategy{ get; set; }

        /// <summary>
        /// <p>Backup delivery relationship</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCopyVaults")]
        public CreateBackupVaultItem[] AutoCopyVaults{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupCustomAutoTime", this.BackupCustomAutoTime);
            this.SetParamSimple(map, prefix + "BackupTimeBeg", this.BackupTimeBeg);
            this.SetParamSimple(map, prefix + "BackupTimeEnd", this.BackupTimeEnd);
            this.SetParamArraySimple(map, prefix + "BackupWeekDays.", this.BackupWeekDays);
            this.SetParamSimple(map, prefix + "BackupIntervalTime", this.BackupIntervalTime);
            this.SetParamSimple(map, prefix + "ReserveDuration", this.ReserveDuration);
            this.SetParamSimple(map, prefix + "CrossRegionsEnable", this.CrossRegionsEnable);
            this.SetParamArraySimple(map, prefix + "CrossRegions.", this.CrossRegions);
            this.SetParamSimple(map, prefix + "CrossRegionSaveDays", this.CrossRegionSaveDays);
            this.SetParamSimple(map, prefix + "BackupTriggerStrategy", this.BackupTriggerStrategy);
            this.SetParamArrayObj(map, prefix + "AutoCopyVaults.", this.AutoCopyVaults);
        }
    }
}

