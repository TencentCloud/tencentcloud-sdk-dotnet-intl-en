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

    public class DescribeTcssSummaryResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Total number of images
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCnt")]
        public ulong? ImageCnt{ get; set; }

        /// <summary>
        /// Number of scanned images
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScannedImageCnt")]
        public ulong? ScannedImageCnt{ get; set; }

        /// <summary>
        /// Number of images to be scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnScannedImageCnt")]
        public ulong? UnScannedImageCnt{ get; set; }

        /// <summary>
        /// Number of local images
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalImageCnt")]
        public ulong? LocalImageCnt{ get; set; }

        /// <summary>
        /// Number of repository images
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepositoryImageCnt")]
        public ulong? RepositoryImageCnt{ get; set; }

        /// <summary>
        /// Number of local images at risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLocalImageCnt")]
        public ulong? RiskLocalImageCnt{ get; set; }

        /// <summary>
        /// Number of repository images at risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskRepositoryImageCnt")]
        public ulong? RiskRepositoryImageCnt{ get; set; }

        /// <summary>
        /// Number of containers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCnt")]
        public ulong? ContainerCnt{ get; set; }

        /// <summary>
        /// Number of containers at risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskContainerCnt")]
        public ulong? RiskContainerCnt{ get; set; }

        /// <summary>
        /// Number of clusters
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterCnt")]
        public ulong? ClusterCnt{ get; set; }

        /// <summary>
        /// Number of clusters at risk
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskClusterCnt")]
        public ulong? RiskClusterCnt{ get; set; }

        /// <summary>
        /// Number of vulnerabilities to be scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnScannedVulCnt")]
        public ulong? UnScannedVulCnt{ get; set; }

        /// <summary>
        /// Number of risk vulnerabilities
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskVulCnt")]
        public ulong? RiskVulCnt{ get; set; }

        /// <summary>
        /// Number of security baseline items to be scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnScannedBaseLineCnt")]
        public ulong? UnScannedBaseLineCnt{ get; set; }

        /// <summary>
        /// Number of security baseline risks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskBaseLineCnt")]
        public ulong? RiskBaseLineCnt{ get; set; }

        /// <summary>
        /// Number of pending (high-risk) events at runtime
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuntimeUnhandleEventCnt")]
        public ulong? RuntimeUnhandleEventCnt{ get; set; }

        /// <summary>
        /// Number of clusters to be scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnScannedClusterCnt")]
        public ulong? UnScannedClusterCnt{ get; set; }

        /// <summary>
        /// Whether images are scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanImageStatus")]
        public bool? ScanImageStatus{ get; set; }

        /// <summary>
        /// Whether clusters are scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanClusterStatus")]
        public bool? ScanClusterStatus{ get; set; }

        /// <summary>
        /// Whether baseline items are scanned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanBaseLineStatus")]
        public bool? ScanBaseLineStatus{ get; set; }

        /// <summary>
        /// Whether vulnerabilities are scanned for
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanVulStatus")]
        public bool? ScanVulStatus{ get; set; }

        /// <summary>
        /// Number of images affected by vulnerabilities
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulRiskImageCnt")]
        public ulong? VulRiskImageCnt{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageCnt", this.ImageCnt);
            this.SetParamSimple(map, prefix + "ScannedImageCnt", this.ScannedImageCnt);
            this.SetParamSimple(map, prefix + "UnScannedImageCnt", this.UnScannedImageCnt);
            this.SetParamSimple(map, prefix + "LocalImageCnt", this.LocalImageCnt);
            this.SetParamSimple(map, prefix + "RepositoryImageCnt", this.RepositoryImageCnt);
            this.SetParamSimple(map, prefix + "RiskLocalImageCnt", this.RiskLocalImageCnt);
            this.SetParamSimple(map, prefix + "RiskRepositoryImageCnt", this.RiskRepositoryImageCnt);
            this.SetParamSimple(map, prefix + "ContainerCnt", this.ContainerCnt);
            this.SetParamSimple(map, prefix + "RiskContainerCnt", this.RiskContainerCnt);
            this.SetParamSimple(map, prefix + "ClusterCnt", this.ClusterCnt);
            this.SetParamSimple(map, prefix + "RiskClusterCnt", this.RiskClusterCnt);
            this.SetParamSimple(map, prefix + "UnScannedVulCnt", this.UnScannedVulCnt);
            this.SetParamSimple(map, prefix + "RiskVulCnt", this.RiskVulCnt);
            this.SetParamSimple(map, prefix + "UnScannedBaseLineCnt", this.UnScannedBaseLineCnt);
            this.SetParamSimple(map, prefix + "RiskBaseLineCnt", this.RiskBaseLineCnt);
            this.SetParamSimple(map, prefix + "RuntimeUnhandleEventCnt", this.RuntimeUnhandleEventCnt);
            this.SetParamSimple(map, prefix + "UnScannedClusterCnt", this.UnScannedClusterCnt);
            this.SetParamSimple(map, prefix + "ScanImageStatus", this.ScanImageStatus);
            this.SetParamSimple(map, prefix + "ScanClusterStatus", this.ScanClusterStatus);
            this.SetParamSimple(map, prefix + "ScanBaseLineStatus", this.ScanBaseLineStatus);
            this.SetParamSimple(map, prefix + "ScanVulStatus", this.ScanVulStatus);
            this.SetParamSimple(map, prefix + "VulRiskImageCnt", this.VulRiskImageCnt);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

