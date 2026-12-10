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

    public class CosAssetFileIdentifyInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>File name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileName")]
        public string FileName{ get; set; }

        /// <summary>
        /// <p>File path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirName")]
        public string DirName{ get; set; }

        /// <summary>
        /// <p>Details of categorical data items</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryDetails")]
        public CosIdentifyCategoryDetail[] CategoryDetails{ get; set; }

        /// <summary>
        /// <p>Bucket information</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketInfo")]
        public CosBucketInfo BucketInfo{ get; set; }

        /// <summary>
        /// <p>Last scan time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public ulong? LastScanTime{ get; set; }

        /// <summary>
        /// <p>Handling status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleStatus")]
        public ulong? HandleStatus{ get; set; }

        /// <summary>
        /// <p>Result unique ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultId")]
        public string ResultId{ get; set; }

        /// <summary>
        /// <p>Rule details</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleDetails")]
        public CosIdentifyRuleDetail[] RuleDetails{ get; set; }

        /// <summary>
        /// <p>Level details</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelDetails")]
        public CosIdentifyLevelDetail[] LevelDetails{ get; set; }

        /// <summary>
        /// <p>Template ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public long? ComplianceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileName", this.FileName);
            this.SetParamSimple(map, prefix + "DirName", this.DirName);
            this.SetParamArrayObj(map, prefix + "CategoryDetails.", this.CategoryDetails);
            this.SetParamObj(map, prefix + "BucketInfo.", this.BucketInfo);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "HandleStatus", this.HandleStatus);
            this.SetParamSimple(map, prefix + "ResultId", this.ResultId);
            this.SetParamArrayObj(map, prefix + "RuleDetails.", this.RuleDetails);
            this.SetParamArrayObj(map, prefix + "LevelDetails.", this.LevelDetails);
            this.SetParamSimple(map, prefix + "ComplianceId", this.ComplianceId);
        }
    }
}

