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

    public class LocalImageAssetInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>appid of the account to which the image belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppId")]
        public ulong? OwnerAppId{ get; set; }

        /// <summary>
        /// <p>Name of the account to which the image belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountName")]
        public string OwnerAccountName{ get; set; }

        /// <summary>
        /// <p>uin of the account to which the image belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>Image ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>Image name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// <p>Image size.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageSize")]
        public ulong? ImageSize{ get; set; }

        /// <summary>
        /// <p>Indicates whether it is the latest image.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLatestImage")]
        public bool? IsLatestImage{ get; set; }

        /// <summary>
        /// <p>Number of vulnerabilities.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCnt")]
        public ulong? VulCnt{ get; set; }

        /// <summary>
        /// <p>Number of trojans.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusCnt")]
        public ulong? VirusCnt{ get; set; }

        /// <summary>
        /// <p>Image repository address.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRepoAddress")]
        public string ImageRepoAddress{ get; set; }

        /// <summary>
        /// <p>Image digests.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageDigest")]
        public string ImageDigest{ get; set; }

        /// <summary>
        /// <p>Image tag.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageTag")]
        public string ImageTag{ get; set; }

        /// <summary>
        /// <p>Last scan time.</p><p>Parameter format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestScanTime")]
        public string LatestScanTime{ get; set; }

        /// <summary>
        /// <p>Scan status.</p><p>Valid values:</p><ul><li>INIT: Unscanned</li><li>SCANNING: Scanning</li><li>FINISH: Scan succeeded</li><li>TIMEOUT: Scan timed out</li><li>FAILED: Scan failed</li><li>STOPPING: Stopping</li><li>CANCELLED: Scan canceled</li><li>CREATING: Creating scan task</li><li>LICENSE_NOT_ENOUGH: Insufficient license</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanStatus")]
        public string ScanStatus{ get; set; }

        /// <summary>
        /// <p>Image creation time.</p><p>Parameter format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCreateTime")]
        public string ImageCreateTime{ get; set; }

        /// <summary>
        /// <p>Number of low-risk vulnerabilities.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLevelVulCnt")]
        public ulong? LowLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of medium-risk vulnerabilities.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumLevelVulCnt")]
        public ulong? MediumLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk vulnerabilities.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelVulCnt")]
        public ulong? HighLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of critical-risk vulnerabilities.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelVulCnt")]
        public ulong? CriticalLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of low-risk trojans.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLevelVirusCnt")]
        public ulong? LowLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of medium-risk trojans.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumLevelVirusCnt")]
        public ulong? MediumLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk trojans.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelVirusCnt")]
        public ulong? HighLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of critical trojans.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelVirusCnt")]
        public ulong? CriticalLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of emergency vulnerabilities.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmergencyVulCnt")]
        public ulong? EmergencyVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of risks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCnt")]
        public ulong? RiskCnt{ get; set; }

        /// <summary>
        /// <p>Reason for scan failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanFailReason")]
        public string ScanFailReason{ get; set; }

        /// <summary>
        /// <p>Solution to scan failure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanSolution")]
        public string ScanSolution{ get; set; }

        /// <summary>
        /// <p>Latest scan task Id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTaskId")]
        public ulong? ScanTaskId{ get; set; }

        /// <summary>
        /// <p>Number of sensitive files.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretFileCnt")]
        public ulong? SecretFileCnt{ get; set; }

        /// <summary>
        /// <p>Number of build risks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuildRiskCnt")]
        public ulong? BuildRiskCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk sensitive files.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelSecretFileCnt")]
        public ulong? HighLevelSecretFileCnt{ get; set; }

        /// <summary>
        /// <p>Number of critical sensitive files.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelSecretFileCnt")]
        public ulong? CriticalLevelSecretFileCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk build risks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelBuildRiskCnt")]
        public ulong? HighLevelBuildRiskCnt{ get; set; }

        /// <summary>
        /// <p>Number of critical build risks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelBuildRiskCnt")]
        public ulong? CriticalLevelBuildRiskCnt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "OwnerAppId", this.OwnerAppId);
            this.SetParamSimple(map, prefix + "OwnerAccountName", this.OwnerAccountName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ImageSize", this.ImageSize);
            this.SetParamSimple(map, prefix + "IsLatestImage", this.IsLatestImage);
            this.SetParamSimple(map, prefix + "VulCnt", this.VulCnt);
            this.SetParamSimple(map, prefix + "VirusCnt", this.VirusCnt);
            this.SetParamSimple(map, prefix + "ImageRepoAddress", this.ImageRepoAddress);
            this.SetParamSimple(map, prefix + "ImageDigest", this.ImageDigest);
            this.SetParamSimple(map, prefix + "ImageTag", this.ImageTag);
            this.SetParamSimple(map, prefix + "LatestScanTime", this.LatestScanTime);
            this.SetParamSimple(map, prefix + "ScanStatus", this.ScanStatus);
            this.SetParamSimple(map, prefix + "ImageCreateTime", this.ImageCreateTime);
            this.SetParamSimple(map, prefix + "LowLevelVulCnt", this.LowLevelVulCnt);
            this.SetParamSimple(map, prefix + "MediumLevelVulCnt", this.MediumLevelVulCnt);
            this.SetParamSimple(map, prefix + "HighLevelVulCnt", this.HighLevelVulCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelVulCnt", this.CriticalLevelVulCnt);
            this.SetParamSimple(map, prefix + "LowLevelVirusCnt", this.LowLevelVirusCnt);
            this.SetParamSimple(map, prefix + "MediumLevelVirusCnt", this.MediumLevelVirusCnt);
            this.SetParamSimple(map, prefix + "HighLevelVirusCnt", this.HighLevelVirusCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelVirusCnt", this.CriticalLevelVirusCnt);
            this.SetParamSimple(map, prefix + "EmergencyVulCnt", this.EmergencyVulCnt);
            this.SetParamSimple(map, prefix + "RiskCnt", this.RiskCnt);
            this.SetParamSimple(map, prefix + "ScanFailReason", this.ScanFailReason);
            this.SetParamSimple(map, prefix + "ScanSolution", this.ScanSolution);
            this.SetParamSimple(map, prefix + "ScanTaskId", this.ScanTaskId);
            this.SetParamSimple(map, prefix + "SecretFileCnt", this.SecretFileCnt);
            this.SetParamSimple(map, prefix + "BuildRiskCnt", this.BuildRiskCnt);
            this.SetParamSimple(map, prefix + "HighLevelSecretFileCnt", this.HighLevelSecretFileCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelSecretFileCnt", this.CriticalLevelSecretFileCnt);
            this.SetParamSimple(map, prefix + "HighLevelBuildRiskCnt", this.HighLevelBuildRiskCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelBuildRiskCnt", this.CriticalLevelBuildRiskCnt);
        }
    }
}

