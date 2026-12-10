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

    public class ImageAssetDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Image digests.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageDigest")]
        public string ImageDigest{ get; set; }

        /// <summary>
        /// <p>Repository address</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageRepoAddress")]
        public string ImageRepoAddress{ get; set; }

        /// <summary>
        /// <p>Repository type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryType")]
        public string RegistryType{ get; set; }

        /// <summary>
        /// <p>Image name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageName")]
        public string ImageName{ get; set; }

        /// <summary>
        /// <p>Image tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageTag")]
        public string ImageTag{ get; set; }

        /// <summary>
        /// <p>Last scan time</p><p>Parameter format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestScanTime")]
        public string LatestScanTime{ get; set; }

        /// <summary>
        /// <p>Scan status</p><p>Enumeration values:</p><ul><li>0: Initial state</li><li>1: Issued</li><li>2: Scanning</li><li>3: Scan complete</li><li>4: Scan timeout</li><li>5: Scan failure</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanStatus")]
        public ulong? ScanStatus{ get; set; }

        /// <summary>
        /// <p>Number of vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCnt")]
        public ulong? VulCnt{ get; set; }

        /// <summary>
        /// <p>Number of Trojans</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirusCnt")]
        public ulong? VirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of sensitive information entries.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveCnt")]
        public ulong? SensitiveCnt{ get; set; }

        /// <summary>
        /// <p>Repository instance id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Image repository name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>Namespace.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>Whether to authorize.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAuthorized")]
        public ulong? IsAuthorized{ get; set; }

        /// <summary>
        /// <p>Image size.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageSize")]
        public ulong? ImageSize{ get; set; }

        /// <summary>
        /// <p>Image ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageId")]
        public string ImageId{ get; set; }

        /// <summary>
        /// <p>Repository region</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryRegion")]
        public string RegistryRegion{ get; set; }

        /// <summary>
        /// <p>Image creation time</p><p>Parameter format: YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCreateTime")]
        public string ImageCreateTime{ get; set; }

        /// <summary>
        /// <p>id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Account name associated with the mirror</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAccountName")]
        public string OwnerAccountName{ get; set; }

        /// <summary>
        /// <p>uin of the associated account of the mirror</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>appid of the account associated with the mirror</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerAppId")]
        public ulong? OwnerAppId{ get; set; }

        /// <summary>
        /// <p>Number of low-risk vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLevelVulCnt")]
        public ulong? LowLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Medium-risk vulnerability count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumLevelVulCnt")]
        public ulong? MediumLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelVulCnt")]
        public ulong? HighLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of critical risk vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelVulCnt")]
        public ulong? CriticalLevelVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of low-risk trojans</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLevelVirusCnt")]
        public ulong? LowLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of medium-risk trojans</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumLevelVirusCnt")]
        public ulong? MediumLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk trojans</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelVirusCnt")]
        public ulong? HighLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of severe trojans</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelVirusCnt")]
        public ulong? CriticalLevelVirusCnt{ get; set; }

        /// <summary>
        /// <p>Number of emergency vulnerabilities</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmergencyVulCnt")]
        public ulong? EmergencyVulCnt{ get; set; }

        /// <summary>
        /// <p>Number of low-risk sensitive data items</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLevelSensitiveCnt")]
        public ulong? LowLevelSensitiveCnt{ get; set; }

        /// <summary>
        /// <p>Number of medium-risk sensitive data items</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MediumLevelSensitiveCnt")]
        public ulong? MediumLevelSensitiveCnt{ get; set; }

        /// <summary>
        /// <p>Number of high-risk sensitive data items</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelSensitiveCnt")]
        public ulong? HighLevelSensitiveCnt{ get; set; }

        /// <summary>
        /// <p>Number of critical sensitive data items</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CriticalLevelSensitiveCnt")]
        public ulong? CriticalLevelSensitiveCnt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageDigest", this.ImageDigest);
            this.SetParamSimple(map, prefix + "ImageRepoAddress", this.ImageRepoAddress);
            this.SetParamSimple(map, prefix + "RegistryType", this.RegistryType);
            this.SetParamSimple(map, prefix + "ImageName", this.ImageName);
            this.SetParamSimple(map, prefix + "ImageTag", this.ImageTag);
            this.SetParamSimple(map, prefix + "LatestScanTime", this.LatestScanTime);
            this.SetParamSimple(map, prefix + "ScanStatus", this.ScanStatus);
            this.SetParamSimple(map, prefix + "VulCnt", this.VulCnt);
            this.SetParamSimple(map, prefix + "VirusCnt", this.VirusCnt);
            this.SetParamSimple(map, prefix + "SensitiveCnt", this.SensitiveCnt);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "IsAuthorized", this.IsAuthorized);
            this.SetParamSimple(map, prefix + "ImageSize", this.ImageSize);
            this.SetParamSimple(map, prefix + "ImageId", this.ImageId);
            this.SetParamSimple(map, prefix + "RegistryRegion", this.RegistryRegion);
            this.SetParamSimple(map, prefix + "ImageCreateTime", this.ImageCreateTime);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "OwnerAccountName", this.OwnerAccountName);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerAppId", this.OwnerAppId);
            this.SetParamSimple(map, prefix + "LowLevelVulCnt", this.LowLevelVulCnt);
            this.SetParamSimple(map, prefix + "MediumLevelVulCnt", this.MediumLevelVulCnt);
            this.SetParamSimple(map, prefix + "HighLevelVulCnt", this.HighLevelVulCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelVulCnt", this.CriticalLevelVulCnt);
            this.SetParamSimple(map, prefix + "LowLevelVirusCnt", this.LowLevelVirusCnt);
            this.SetParamSimple(map, prefix + "MediumLevelVirusCnt", this.MediumLevelVirusCnt);
            this.SetParamSimple(map, prefix + "HighLevelVirusCnt", this.HighLevelVirusCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelVirusCnt", this.CriticalLevelVirusCnt);
            this.SetParamSimple(map, prefix + "EmergencyVulCnt", this.EmergencyVulCnt);
            this.SetParamSimple(map, prefix + "LowLevelSensitiveCnt", this.LowLevelSensitiveCnt);
            this.SetParamSimple(map, prefix + "MediumLevelSensitiveCnt", this.MediumLevelSensitiveCnt);
            this.SetParamSimple(map, prefix + "HighLevelSensitiveCnt", this.HighLevelSensitiveCnt);
            this.SetParamSimple(map, prefix + "CriticalLevelSensitiveCnt", this.CriticalLevelSensitiveCnt);
        }
    }
}

