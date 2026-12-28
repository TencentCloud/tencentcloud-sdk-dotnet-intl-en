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

    public class ImageCICDAccessToken : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CI/CD Token Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>CI/CD name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Desensitized CI/CD Token.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Token")]
        public string Token{ get; set; }

        /// <summary>
        /// <p>Retention period of scan results.</p><p>Unit: day.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// <p>Number of scanned images.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCnt")]
        public ulong? ImageCnt{ get; set; }

        /// <summary>
        /// <p>Number of scanned files.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IaCFileCnt")]
        public ulong? IaCFileCnt{ get; set; }

        /// <summary>
        /// <p>Account name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountName")]
        public string OwnerAccountName{ get; set; }

        /// <summary>
        /// <p>Account uin.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>Account appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppId")]
        public ulong? OwnerAppId{ get; set; }

        /// <summary>
        /// <p>Latest scan status.</p><p>Valid values:</p><ul><li>NOT_SCANNED: Not scanned</li><li>SCANNING: Scanning</li><li>SCAN_EXCEPTION: Scan exception</li><li>FINISHED: Scanned</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanStatus")]
        public string LastScanStatus{ get; set; }

        /// <summary>
        /// <p>Latest CI/CD scan status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCICDScanStatus")]
        public string LastCICDScanStatus{ get; set; }

        /// <summary>
        /// <p>Latest CI/CD scan time.</p><p>Format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCICDScanTime")]
        public string LastCICDScanTime{ get; set; }

        /// <summary>
        /// <p>Reason for the last CI/CD scan failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CICDScanFailReason")]
        public string CICDScanFailReason{ get; set; }

        /// <summary>
        /// <p>Solution to the last CI/CD scan failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CICDScanSolution")]
        public string CICDScanSolution{ get; set; }

        /// <summary>
        /// <p>Latest IaC scan status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastIaCScanStatus")]
        public string LastIaCScanStatus{ get; set; }

        /// <summary>
        /// <p>Latest IaC scan time.</p><p>Format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastIaCScanTime")]
        public string LastIaCScanTime{ get; set; }

        /// <summary>
        /// <p>Reason for the last IaC scan failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IaCScanFailReason")]
        public string IaCScanFailReason{ get; set; }

        /// <summary>
        /// <p>Solution to the last IaC scan failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IaCScanSolution")]
        public string IaCScanSolution{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Token", this.Token);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "ImageCnt", this.ImageCnt);
            this.SetParamSimple(map, prefix + "IaCFileCnt", this.IaCFileCnt);
            this.SetParamSimple(map, prefix + "OwnerAccountName", this.OwnerAccountName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerAppId", this.OwnerAppId);
            this.SetParamSimple(map, prefix + "LastScanStatus", this.LastScanStatus);
            this.SetParamSimple(map, prefix + "LastCICDScanStatus", this.LastCICDScanStatus);
            this.SetParamSimple(map, prefix + "LastCICDScanTime", this.LastCICDScanTime);
            this.SetParamSimple(map, prefix + "CICDScanFailReason", this.CICDScanFailReason);
            this.SetParamSimple(map, prefix + "CICDScanSolution", this.CICDScanSolution);
            this.SetParamSimple(map, prefix + "LastIaCScanStatus", this.LastIaCScanStatus);
            this.SetParamSimple(map, prefix + "LastIaCScanTime", this.LastIaCScanTime);
            this.SetParamSimple(map, prefix + "IaCScanFailReason", this.IaCScanFailReason);
            this.SetParamSimple(map, prefix + "IaCScanSolution", this.IaCScanSolution);
        }
    }
}

