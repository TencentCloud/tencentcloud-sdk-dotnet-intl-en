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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class FileArrivalConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>COS bucket name where the matched file resides</p><p>Example: dlc-sh-store-139153****</p><p>Optional. If specified, it will be ignored.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucket")]
        public string CosBucket{ get; set; }

        /// <summary>
        /// <p>COS region where the matched file resides</p><p>Example: ap-shanghai</p><p>Optional. If specified, it will be ignored.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosRegion")]
        public string CosRegion{ get; set; }

        /// <summary>
        /// <p>File storage path</p><p>Example: cosn://dlc-sh-store-139153****/test/</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileStoragePath")]
        public string FileStoragePath{ get; set; }

        /// <summary>
        /// <p>File name matching rule</p><p>Examples:</p><ul><li>Empty: all files in the current listening scope</li><li><code>*.csv: any file name ending with .csv</code></li><li><code>orders_*.csv: file names starting with orders_ and ending with .csv</code></li><li>orders.csv: exact match of orders.csv</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileNamePattern")]
        public string FileNamePattern{ get; set; }

        /// <summary>
        /// <p>Whether to include subdirectories</p><p>Default value: false</p><p>Whether to recursively match subdirectories. Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Recursive")]
        public bool? Recursive{ get; set; }

        /// <summary>
        /// <p>Minimum trigger interval</p><p>Parameter format: number</p><p>Default value: 300</p><p>Unit: second. Default value: 300 seconds (5 minutes). Valid range: 60–86400 seconds (1–1440 minutes). Minimum interval between two triggers. Files that arrive within this interval will not trigger a run until the interval ends.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinTriggerIntervalTime")]
        public string MinTriggerIntervalTime{ get; set; }

        /// <summary>
        /// <p>Batch waiting time</p><p>Parameter format: number</p><p>Default value: 120</p><p>Unit: second. Default value: 120 seconds (2 minutes). Valid range: 60–3600 seconds (1–60 minutes). The run is triggered after this period of time following file arrival. If a new file arrives during the waiting period, the timer restarts.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchWaitTime")]
        public string BatchWaitTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CosBucket", this.CosBucket);
            this.SetParamSimple(map, prefix + "CosRegion", this.CosRegion);
            this.SetParamSimple(map, prefix + "FileStoragePath", this.FileStoragePath);
            this.SetParamSimple(map, prefix + "FileNamePattern", this.FileNamePattern);
            this.SetParamSimple(map, prefix + "Recursive", this.Recursive);
            this.SetParamSimple(map, prefix + "MinTriggerIntervalTime", this.MinTriggerIntervalTime);
            this.SetParamSimple(map, prefix + "BatchWaitTime", this.BatchWaitTime);
        }
    }
}

